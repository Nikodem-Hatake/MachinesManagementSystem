using MachinesManagementSystem.AggregationRequestSender;
using MachinesManagementSystem.AggregationRequestSender.ServiceContracts;
using MachinesManagementSystem.AggregationRequestSender.Services;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton<IRequestSender, RequestSender>();
builder.Services.AddHostedService<Worker>();

var host = builder.Build();

host.Run();