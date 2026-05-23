using AppCore.Entities;
using AppCore.Enums;
using AppCore.Interfaces;

namespace Infrastructure.Memory;

public class MemoryParkingGateRepository : MemoryGenericRepository<ParkingGate>, IParkingGateRepository
{
    public MemoryParkingGateRepository()
    {
        var gate1 = new ParkingGate
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Name = "Entry Gate",
            Type = GateType.Entry,
            Location = "Main Gate",
            IsOperational = false
        };

        var gate2 = new ParkingGate
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            Name = "Exit Gate",
            Type = GateType.Exit,
            Location = "Back Gate",
            IsOperational = true
        };

        _data.Add(gate1.Id, gate1);
        _data.Add(gate2.Id, gate2);
    }

    public Task<ParkingGate?> GetByNameAsync(string name)
    {
        var gate = _data.Values.FirstOrDefault(g => g.Name == name);
        return Task.FromResult(gate);
    }
}
