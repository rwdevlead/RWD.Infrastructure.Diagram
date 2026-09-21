using RWD.Infrastructure.Diagram.Core.Domain.Entities;

namespace RWD.Infrastructure.Diagram.Tests.Core;

public class EntityTests
{
    [Fact]
    public void BaseEntity_InitializesWithCurrentUtcTimestamp()
    {
        var before = DateTime.UtcNow;
        var hardware = new Hardware { Name = "Server-01" };
        var after = DateTime.UtcNow;

        Assert.True(hardware.CreatedAt >= before && hardware.CreatedAt <= after);
        Assert.True(hardware.UpdatedAt >= before && hardware.UpdatedAt <= after);
        Assert.Equal(0, hardware.Id);
    }

    [Fact]
    public void Hardware_DefaultsCollectionsToEmpty()
    {
        var hardware = new Hardware { Name = "Main-Node" };

        Assert.NotNull(hardware.VirtualMachines);
        Assert.Empty(hardware.VirtualMachines);
        Assert.NotNull(hardware.Apps);
        Assert.Empty(hardware.Apps);
        Assert.NotNull(hardware.StoragePools);
        Assert.Empty(hardware.StoragePools);
    }

    [Fact]
    public void VirtualMachine_CanAssociateWithHardware()
    {
        var hardware = new Hardware { Id = 1, Name = "Host-1" };
        var vm = new VirtualMachine
        {
            Id = 10,
            Name = "VM-Ubuntu",
            HardwareId = hardware.Id,
            Hardware = hardware
        };

        Assert.Equal(1, vm.HardwareId);
        Assert.Equal("Host-1", vm.Hardware?.Name);
    }

    [Fact]
    public void App_CanMapPortsAndUrl()
    {
        var app = new App
        {
            Name = "Prometheus",
            Port = 9090,
            Https = true,
            Url = "https://prometheus.internal"
        };

        Assert.Equal("Prometheus", app.Name);
        Assert.Equal(9090, app.Port);
        Assert.True(app.Https);
        Assert.Equal("https://prometheus.internal", app.Url);
    }
}
