using MachinesManagementSystem.DataAdder;
using MachinesManagementSystem.DataAdder.ServiceContracts;
using MachinesManagementSystem.DataAdder.Services;
using MachinesManagementSystem.DataAdder.SqLite;
using Serilog;

var builder = Host.CreateApplicationBuilder(args);

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();
builder.Logging.ClearProviders();
builder.Services.AddSerilog();

builder.Services.AddDbContextFactory<SqLiteDbContext>();
builder.Services.AddHttpClient("WebAPI", options =>
{
    options.BaseAddress = new(builder.Configuration.GetConnectionString("WebAPI"));
});
builder.Services.AddSingleton<IDataAdderToAPI, DataAdderToAPI>();
builder.Services.AddSingleton<ISqLiteDatabaseService, SqLiteDatabaseService>();
builder.Services.AddSingleton<IQueueDataReceiver, QueueDataReceiver>();
builder.Services.AddHostedService<Worker>();

var host = builder.Build();

host.Run();