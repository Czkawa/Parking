using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using AppCore.Dtos.Gates;
using AppCore.Dtos.Login;
using AppCore.Dtos.Tariffs;
using AppCore.Enums;
using AppCore.Interfaces;
using Infrastructure.EntityFramework.Context;
using Infrastructure.EntityFramework.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Parking.Tests;

public class ParkingAdminApiTests : IClassFixture<ParkingAppTestFactory<Program>>
{
    private readonly ParkingAppTestFactory<Program> _factory;
    private readonly HttpClient _client;

    public ParkingAdminApiTests(ParkingAppTestFactory<Program> factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Admin_CanCreateTariff()
    {
        await PrepareDatabaseAndLoginAsAdmin();

        var response = await _client.PostAsJsonAsync(
            "/api/tariffs",
            new CreateTariffDto("Regular", 15, 8.50m, 60m, TariffType.Regular.ToString()));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Admin_CanUpdateTariff()
    {
        await PrepareDatabaseAndLoginAsAdmin();

        var createResponse = await _client.PostAsJsonAsync(
            "/api/tariffs",
            new CreateTariffDto("Regular", 15, 8.50m, 60m, TariffType.Regular.ToString()));

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var created = await createResponse.Content.ReadFromJsonAsync<ParkingTariffDto>();

        var response = await _client.PutAsJsonAsync(
            $"/api/tariffs/{created!.Id}",
            new UpdateTariffDto("Regular Updated", 30, 10m, 80m, TariffType.Regular.ToString()));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Admin_CanActivateTariff()
    {
        await PrepareDatabaseAndLoginAsAdmin();

        var createResponse = await _client.PostAsJsonAsync(
            "/api/tariffs",
            new CreateTariffDto("Weekend", 20, 6m, 40m, TariffType.Weekend.ToString()));

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var created = await createResponse.Content.ReadFromJsonAsync<ParkingTariffDto>();

        var response = await _client.PatchAsync(
            $"/api/tariffs/{created!.Id}/activate",
            null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Admin_CanDeactivateTariff()
    {
        await PrepareDatabaseAndLoginAsAdmin();

        var createResponse = await _client.PostAsJsonAsync(
            "/api/tariffs",
            new CreateTariffDto("Night", 10, 4m, 30m, TariffType.Night.ToString()));

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var created = await createResponse.Content.ReadFromJsonAsync<ParkingTariffDto>();

        await _client.PatchAsync(
            $"/api/tariffs/{created!.Id}/activate",
            null);

        var response = await _client.PatchAsync(
            $"/api/tariffs/{created.Id}/deactivate",
            null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Admin_CanCreateGate()
    {
        await PrepareDatabaseAndLoginAsAdmin();

        var response = await _client.PostAsJsonAsync(
            "/api/gates",
            new CreateGateDto("Brama A", GateType.Entry.ToString(), "Lokalizacja A"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Admin_CanEnableGate()
    {
        await PrepareDatabaseAndLoginAsAdmin();

        var createResponse = await _client.PostAsJsonAsync(
            "/api/gates",
            new CreateGateDto("Brama B", GateType.Entry.ToString(), "Lokalizacja B"));

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var created = await createResponse.Content.ReadFromJsonAsync<ParkingGateDto>();

        var response = await _client.PatchAsync(
            $"/api/gates/{created!.Id}/enable",
            null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Admin_CanDisableGate()
    {
        await PrepareDatabaseAndLoginAsAdmin();

        var createResponse = await _client.PostAsJsonAsync(
            "/api/gates",
            new CreateGateDto("Brama C", GateType.Exit.ToString(), "Lokalizacja C"));

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var created = await createResponse.Content.ReadFromJsonAsync<ParkingGateDto>();

        await _client.PatchAsync(
            $"/api/gates/{created!.Id}/enable",
            null);

        var response = await _client.PatchAsync(
            $"/api/gates/{created.Id}/disable",
            null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private async Task PrepareDatabaseAndLoginAsAdmin()
    {
        const string email = "admin@test.pl";
        const string password = "Admin123!";

        _client.DefaultRequestHeaders.Authorization = null;

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ParkingDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<AppRole>>();

            await db.Database.EnsureDeletedAsync();
            await db.Database.EnsureCreatedAsync();

            var roleName = UserRole.Administrator.ToString();

            if (!await roleManager.RoleExistsAsync(roleName))
            {
                var roleResult = await roleManager.CreateAsync(new AppRole(roleName));
                Assert.True(roleResult.Succeeded,
                    string.Join(", ", roleResult.Errors.Select(e => e.Description)));
            }

            var admin = new AppUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FirstName = "Test",
                LastName = "Admin",
                FullName = "Test Admin",
                Department = "IT",
                Status = SystemUserStatus.Active,
                CreatedAt = DateTime.UtcNow
            };

            var createResult = await userManager.CreateAsync(admin, password);
            Assert.True(createResult.Succeeded,
                string.Join(", ", createResult.Errors.Select(e => e.Description)));

            var addRoleResult = await userManager.AddToRoleAsync(admin, roleName);
            Assert.True(addRoleResult.Succeeded,
                string.Join(", ", addRoleResult.Errors.Select(e => e.Description)));

            await db.SaveChangesAsync();
        }

        var loginResponse = await _client.PostAsJsonAsync(
            "/api/auth/login",
            new LoginDto
            {
                Email = email,
                Password = password
            });

        var loginContent = await loginResponse.Content.ReadAsStringAsync();

        Assert.True(
            loginResponse.IsSuccessStatusCode,
            $"Login failed. Status={loginResponse.StatusCode}, Body={loginContent}");

        var auth = await loginResponse.Content.ReadFromJsonAsync<AuthResponseDto>();

        Assert.NotNull(auth);
        Assert.False(string.IsNullOrWhiteSpace(auth!.AccessToken));

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", auth.AccessToken);
    }
}