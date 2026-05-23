using AppCore.Module;
using AppCore.Interfaces;
using Infrastructure.Memory;
using WebApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthorization();
builder.Services.AddAppCoreModule(builder.Configuration);
builder.Services.AddExceptionHandler<ProblemDetailsExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddControllers(options =>
{
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});
builder.Services.AddSingleton<IVehicleRepository, MemoryVehicleRepository>();
builder.Services.AddSingleton<IParkingSessionRepository, MemoryParkingSessionRepository>();
builder.Services.AddSingleton<IParkingGateRepository, MemoryParkingGateRepository>();
builder.Services.AddSingleton<ICameraCaptureRepository, MemoryCameraCaptureRepository>();
builder.Services.AddSingleton<IParkingUnitOfWork, MemoryParkingUnitOfWork>();
builder.Services.AddSingleton<IParkingGateService, MemoryParkingGateService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.UseExceptionHandler();
app.MapControllers();

app.Run();
