using MachinesManagementSystem.MachinesManager;
using MachinesManagementSystem.MachinesManager.ServiceContracts;
using MachinesManagementSystem.MachinesManager.Services;
using MachinesManagementSystem.MachinesManager.SqLite;
using Serilog;

var builder = Host.CreateApplicationBuilder(args);

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();
builder.Logging.ClearProviders();
builder.Services.AddSerilog();

builder.Services.AddDbContextFactory<SqLiteDbContext>();
builder.Services.AddSingleton<ISqLiteDatabaseService, SqLiteDatabaseService>();
builder.Services.AddSingleton<IMachinesManager, FakeMachinesManager>();
builder.Services.AddSingleton<IQueueDataAdder, QueueDataAdder>();
builder.Services.AddSingleton<IQueueDataReceiver, QueueDataReceiver>();
builder.Services.AddHostedService<Worker>();

var host = builder.Build();

host.Run();