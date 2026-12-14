using MachinesManagementSystem.DataAdder;
using MachinesManagementSystem.DataAdder.ServiceContracts;
using MachinesManagementSystem.DataAdder.Services;
using MachinesManagementSystem.DataAdder.SqLite;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddLogging();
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