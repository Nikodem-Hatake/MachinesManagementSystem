using MachinesManagementSystem.MachinesManager;
using MachinesManagementSystem.MachinesManager.ServiceContracts;
using MachinesManagementSystem.MachinesManager.Services;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddLogging();
builder.Services.AddSingleton<IMachinesManager, FakeMachinesManager>();
builder.Services.AddSingleton<IQueueDataAdder, QueueDataAdder>();
builder.Services.AddSingleton<IQueueDataReceiver, QueueDataReceiver>();
builder.Services.AddHostedService<Worker>();

var host = builder.Build();

host.Run();