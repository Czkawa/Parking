using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Infrastructure.EntityFramework.Context;

public class ParkingDbContextFactory : IDesignTimeDbContextFactory<ParkingDbContext>
{
    public ParkingDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ParkingDbContext>();
        optionsBuilder.UseSqlite("Data Source=/Users/julia/Downloads/Backend/Infrastructure/parking.db");
        return new ParkingDbContext(optionsBuilder.Options);
    }
}
