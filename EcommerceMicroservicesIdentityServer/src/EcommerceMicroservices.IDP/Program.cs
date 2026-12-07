using EcommerceMicroservices.IDP.Extensions;
using EcommerceMicroservices.IDP.Persistence;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

Log.Information("Starting up");
var builder = WebApplication.CreateBuilder(args);
Log.Information($"Start {builder.Environment.ApplicationName} up");
try {
    builder.AddAppConfigurations();
    builder.Host.ConfigureSerilog();
    var app = builder
        .ConfigureServices()
        .ConfigurePipeline();

    await app.MigrateDatabaseAsync(builder.Configuration);
    //// Migration must be done before seeding data
    await app.Services.EnsureSeedDataAsync();

    app.Run();
}
catch (Exception ex) {
    var type = ex.GetType().Name;
    if (type.Equals("StopTheHostException", StringComparison.Ordinal) ||
        type.Equals("HostAbortedException", StringComparison.Ordinal))
        throw;

    Log.Fatal(ex, $"Unhandled exception: {ex.Message}");
    throw;
}
finally {
    Log.Information($"Shutdown {builder.Environment.ApplicationName} complete");
    Log.CloseAndFlush();
}