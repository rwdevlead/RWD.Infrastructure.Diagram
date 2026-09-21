using Microsoft.EntityFrameworkCore;
using RWD.Infrastructure.Diagram.Core.Domain.Entities;
using RWD.Infrastructure.Diagram.Infrastructure.Persistence;

namespace RWD.Infrastructure.Diagram.Tests.Infrastructure;

public class RepositoryTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly Repository<Hardware> _hardwareRepo;

    public RepositoryTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        _hardwareRepo = new Repository<Hardware>(_context);
    }

    [Fact]
    public async Task AddAsync_AddsEntitySuccessfully()
    {
        var hardware = new Hardware { Name = "Hypervisor-Alpha" };

        var result = await _hardwareRepo.AddAsync(hardware);
        await _context.SaveChangesAsync();

        Assert.NotNull(result);
        Assert.True(result.Id > 0);

        var retrieved = await _hardwareRepo.GetByIdAsync(result.Id);
        Assert.NotNull(retrieved);
        Assert.Equal("Hypervisor-Alpha", retrieved.Name);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllEntities()
    {
        await _hardwareRepo.AddAsync(new Hardware { Name = "Node-1" });
        await _hardwareRepo.AddAsync(new Hardware { Name = "Node-2" });
        await _context.SaveChangesAsync();

        var all = (await _hardwareRepo.GetAllAsync()).ToList();

        Assert.Equal(2, all.Count);
        Assert.Contains(all, h => h.Name == "Node-1");
        Assert.Contains(all, h => h.Name == "Node-2");
    }

    [Fact]
    public async Task DeleteAsync_RemovesEntity()
    {
        var entity = await _hardwareRepo.AddAsync(new Hardware { Name = "Temp-Node" });
        await _context.SaveChangesAsync();

        await _hardwareRepo.DeleteAsync(entity.Id);
        await _context.SaveChangesAsync();

        var retrieved = await _hardwareRepo.GetByIdAsync(entity.Id);
        Assert.Null(retrieved);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
