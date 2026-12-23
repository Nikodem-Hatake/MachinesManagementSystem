using MachinesManagementSystem.AggregationRequestSender;
using MachinesManagementSystem.AggregationRequestSender.ServiceContracts;
using MachinesManagementSystem.AggregationRequestSender.Services;
using Serilog;

var builder = Host.CreateApplicationBuilder(args);

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();
builder.Logging.ClearProviders();
builder.Services.AddSerilog();

builder.Services.AddSingleton<IRequestSender, RequestSender>();
builder.Services.AddHostedService<Worker>();

var host = builder.Build();

host.Run();