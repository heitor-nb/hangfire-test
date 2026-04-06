using Hangfire;
using Hangfire.SqlServer;
using HangfireTest;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddTransient<TestJob>();
builder.Services.AddHostedService<HangfireBootstrapService>();

builder.Services.AddHangfire(config =>
{
    config.SetDataCompatibilityLevel(CompatibilityLevel.Version_180);
    config.UseSimpleAssemblyNameTypeSerializer();
    config.UseRecommendedSerializerSettings();
    config.UseSqlServerStorage(
        builder.Configuration.GetConnectionString("Hangfire"),
        new SqlServerStorageOptions { PrepareSchemaIfNecessary = true });
});

builder.Services.AddHangfireServer();

var host = builder.Build();

host.Run();
