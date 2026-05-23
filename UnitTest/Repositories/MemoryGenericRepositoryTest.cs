using AppCore.Entities;
using Infrastructure.Memory;
using AppCore.Interfaces;
using Xunit;

namespace UnitTest.Repositories;

public class MemoryGenericRepositoryTest
{
    private readonly IGenericRepositoryAsync<Vehicle> _repo;

    public MemoryGenericRepositoryTest()
    {
        // Inicjalizacja nowego repozytorium przed każdym testem
        _repo = new MemoryGenericRepository<Vehicle>();
    }

    [Fact]
    public async Task AddVehicleToRepositoryTestAsync()
    {
        // Arrange
        var expected = new Vehicle
        {
            LicensePlate = "TK 8434Y",
            Brand = "Toyota",
            Color = "Srebrny"
        };

        // Act
        await _repo.AddAsync(expected);

        // Assert
        var actual = await _repo.FindByIdAsync(expected.Id);
        Assert.NotNull(actual);
        Assert.Equal(expected, actual);
        Assert.NotEqual(Guid.Empty, expected.Id);
        Assert.Equal(expected.Id, actual?.Id);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnAllVehicles()
    {
        // Arrange
        var v1 = new Vehicle { Id = Guid.NewGuid(), LicensePlate = "WA 12345" };
        var v2 = new Vehicle { Id = Guid.NewGuid(), LicensePlate = "KR 67890" };
        await _repo.AddAsync(v1);
        await _repo.AddAsync(v2);

        // Act
        var result = await _repo.FindAllAsync();

        // Assert
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task RemoveByIdAsync_ShouldDeleteVehicle()
    {
        // Arrange
        var id = Guid.NewGuid();
        var vehicle = new Vehicle { Id = id, LicensePlate = "TEST" };
        await _repo.AddAsync(vehicle);

        // Act
        await _repo.RemoveByIdAsync(id);

        // Assert
        var result = await _repo.FindByIdAsync(id);
        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyExistingVehicle()
    {
        // Arrange
        var id = Guid.NewGuid();
        var vehicle = new Vehicle { Id = id, LicensePlate = "STARY", Brand = "Audi" };
        await _repo.AddAsync(vehicle);

        var updatedVehicle = new Vehicle { Id = id, LicensePlate = "NOWY", Brand = "Audi" };

        // Act
        await _repo.UpdateAsync(updatedVehicle);

        // Assert
        var result = await _repo.FindByIdAsync(id);
        Assert.Equal("NOWY", result?.LicensePlate);
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrowWhenVehicleDoesNotExist()
    {
        // Arrange
        var vehicle = new Vehicle { Id = Guid.NewGuid(), LicensePlate = "BRAK" };

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _repo.UpdateAsync(vehicle));
    }

    [Fact]
    public async Task RemoveByIdAsync_ShouldThrowWhenVehicleDoesNotExist()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _repo.RemoveByIdAsync(id));
    }

    [Fact]
    public async Task FindPagedAsync_ShouldReturnCorrectPage()
    {
        // Arrange
        for (int i = 1; i <= 5; i++)
        {
            await _repo.AddAsync(new Vehicle { Id = Guid.NewGuid(), LicensePlate = $"PLATE {i}" });
        }

        // Act
        var result = await _repo.FindPagedAsync(page: 1, pageSize: 3);

        // Assert
        Assert.Equal(3, result.Items.Count);
        Assert.Equal(5, result.TotalCount);
        Assert.Equal(2, result.TotalPages);
        Assert.True(result.HasNext);
    }
}
