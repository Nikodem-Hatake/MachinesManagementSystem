using MachinesManagementSystem.WebAPI.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.AddAuthenticationWithAuthorization();
builder.AddCors();
builder.AddDbContextFactory();
builder.AddDistributedCache();
builder.AddLogging();
builder.AddSwagger();
builder.AddApplicationCoreServices();

var app = builder.Build();

app.UseApplicationCoreMiddlewares();
app.MapApplicationEndpoints();

app.Run();

public partial class Program { }