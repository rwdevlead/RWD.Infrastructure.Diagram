using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using RWD.Infrastructure.Diagram.Api.Dtos;
using RWD.Infrastructure.Diagram.Api.Endpoints;
using RWD.Infrastructure.Diagram.Core.Domain.Entities;

namespace RWD.Infrastructure.Diagram.Tests.Api;

/// <summary>
/// Integration tests for core Minimal API endpoints using <see cref="WebApplicationFactory{TEntryPoint}"/>
/// backed by an isolated temporary SQLite database.
/// </summary>
public class ApiIntegrationTests : IDisposable
{
    private readonly string _dbPath;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public ApiIntegrationTests()
    {
        _dbPath = Path.Combine(Path.GetTempPath(), $"infradraw_api_test_{Guid.NewGuid():N}.db");
        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Production");
                builder.UseSetting("DATABASE_URL", _dbPath);
            });
        _client = _factory.CreateClient();
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
        if (File.Exists(_dbPath))
        {
            File.Delete(_dbPath);
        }
    }

    [Fact]
    public async Task HealthEndpoint_ReturnsOk()
    {
        var response = await _client.GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task HardwareCrud_CreateGetDelete_WorksEndToEnd()
    {
        var request = new HardwareRequest(
            Name: "pve-node-01",
            Hostname: "pve01.lab.local",
            IpAddress: "10.0.10.10",
            MacAddress: null,
            Cpu: "EPYC 7313P",
            RamGb: 128,
            Os: "Proxmox VE",
            Make: null,
            Model: null,
            SerialNumber: null,
            Location: "Rack A",
            Notes: null);

        var createRes = await _client.PostAsJsonAsync("/api/hardware", request);
        Assert.Equal(HttpStatusCode.Created, createRes.StatusCode);

        var created = await createRes.Content.ReadFromJsonAsync<ApiResponse<HardwareResponse>>();
        Assert.NotNull(created?.Data);
        Assert.Equal("pve-node-01", created.Data.Name);

        var getRes = await _client.GetFromJsonAsync<ApiResponse<HardwareResponse>>($"/api/hardware/{created.Data.Id}");
        Assert.NotNull(getRes?.Data);
        Assert.Equal("10.0.10.10", getRes.Data.IpAddress);

        var delRes = await _client.DeleteAsync($"/api/hardware/{created.Data.Id}");
        Assert.Equal(HttpStatusCode.OK, delRes.StatusCode);

        var missingRes = await _client.GetAsync($"/api/hardware/{created.Data.Id}");
        Assert.Equal(HttpStatusCode.NotFound, missingRes.StatusCode);
    }

    [Fact]
    public async Task InventorySearch_ReturnsMatches_AndRejectsEmptyQuery()
    {
        var badRes = await _client.GetAsync("/api/inventory/search?q=");
        Assert.Equal(HttpStatusCode.BadRequest, badRes.StatusCode);

        await _client.PostAsJsonAsync("/api/hardware", new HardwareRequest(
            "nas-01", "nas01.local", "10.0.10.50", null, null, null, null, null, null, null, null, null));

        var searchRes = await _client.GetFromJsonAsync<ApiResponse<List<InventorySearchResult>>>("/api/inventory/search?q=nas");
        Assert.NotNull(searchRes?.Data);
        Assert.Contains(searchRes.Data, r => r.EntityType == "hardware" && r.Name == "nas-01");
    }

    [Fact]
    public async Task InventoryExportImport_RoundTrip_PreservesData()
    {
        await _client.PostAsJsonAsync("/api/hardware", new HardwareRequest(
            "host-before-export", "host.local", "10.0.10.20", null, null, null, null, null, null, null, null, null));

        var exportRes = await _client.GetFromJsonAsync<ApiResponse<DatabaseExport>>("/api/inventory/export");
        Assert.NotNull(exportRes?.Data);
        Assert.Single(exportRes.Data.Hardware!);

        // Add another host after export, then restore snapshot to verify wipe + re-insert
        await _client.PostAsJsonAsync("/api/hardware", new HardwareRequest(
            "host-after-export", null, null, null, null, null, null, null, null, null, null, null));

        var importRes = await _client.PostAsJsonAsync("/api/inventory/import", exportRes.Data);
        Assert.Equal(HttpStatusCode.OK, importRes.StatusCode);

        var hardwareList = await _client.GetFromJsonAsync<ApiResponse<List<HardwareResponse>>>("/api/hardware");
        Assert.NotNull(hardwareList?.Data);
        var restored = Assert.Single(hardwareList.Data);
        Assert.Equal("host-before-export", restored.Name);
    }

    [Fact]
    public async Task InventoryImport_WhenInsertFails_RollsBackAndPreservesExistingData()
    {
        var createRes = await _client.PostAsJsonAsync("/api/hardware", new HardwareRequest(
            "existing-host", "existing.local", "10.0.10.30", null, null, null, null, null, null, null, null, null));
        Assert.Equal(HttpStatusCode.Created, createRes.StatusCode);

        // Invalid snapshot: VirtualMachine references a nonexistent HardwareId (violates FK constraint)
        var invalidImport = new DatabaseExport
        {
            ExportedAt = DateTime.UtcNow,
            VirtualMachines =
            [
                new VirtualMachine
                {
                    Id = 1,
                    HardwareId = 99999,
                    Name = "orphan-vm"
                }
            ]
        };

        var importRes = await _client.PostAsJsonAsync("/api/inventory/import", invalidImport);
        Assert.Equal(HttpStatusCode.BadRequest, importRes.StatusCode);

        // Existing data must still be intact because the transaction rolled back
        var hardwareList = await _client.GetFromJsonAsync<ApiResponse<List<HardwareResponse>>>("/api/hardware");
        Assert.NotNull(hardwareList?.Data);
        var preserved = Assert.Single(hardwareList.Data);
        Assert.Equal("existing-host", preserved.Name);
    }
}
