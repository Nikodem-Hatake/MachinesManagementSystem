using MachinesManagementSystem.MachinesManager;
using MachinesManagementSystem.MachinesManager.ServiceContracts;
using MachinesManagementSystem.MachinesManager.Services;
using MachinesManagementSystem.MachinesManager.SqLite;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddLogging();
builder.Services.AddDbContextFactory<SqLiteDbContext>();
builder.Services.AddSingleton<ISqLiteDatabaseService, SqLiteDatabaseService>();
builder.Services.AddSingleton<IMachinesManager, FakeMachinesManager>();
builder.Services.AddSingleton<IQueueDataAdder, QueueDataAdder>();
builder.Services.AddSingleton<IQueueDataReceiver, QueueDataReceiver>();
builder.Services.AddHostedService<Worker>();

var host = builder.Build();

host.Run();