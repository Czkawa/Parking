using Infrastructure.EntityFramework.Context;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Parking.Tests;

public class ParkingAppTestFactory<TProgram>
    : WebApplicationFactory<TProgram>
    where TProgram : class
{
    private static readonly InMemoryDatabaseRoot DatabaseRoot = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<ParkingDbContext>();
            services.RemoveAll<DbContextOptions<ParkingDbContext>>();

            services.AddDbContext<ParkingDbContext>(options =>
            {
                options.UseInMemoryDatabase("ParkingTestDb", DatabaseRoot);
            });
        });
    }
}