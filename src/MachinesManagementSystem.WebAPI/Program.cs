using MachinesManagementSystem.Core.Hubs;
using MachinesManagementSystem.Core.ServiceContracts;
using MachinesManagementSystem.Core.Services;
using MachinesManagementSystem.Domain.Identity;
using MachinesManagementSystem.Domain.RepositoryContracts;
using MachinesManagementSystem.Infrastructure;
using MachinesManagementSystem.Infrastructure.Repositories;
using MachinesManagementSystem.Shared;
using MachinesManagementSystem.WebAPI.Extensions;
using MachinesManagementSystem.WebAPI.Filters;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using RabbitMQ.Client;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
    options.Password.RequiredUniqueChars = 1;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddUserStore<UserStore<ApplicationUser, ApplicationRole, ApplicationDbContext, Guid>>()
    .AddRoleStore<RoleStore<ApplicationRole, ApplicationDbContext, Guid>>();
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new()
        {
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes
                (builder.Configuration["JWTSettings:Key"])),
            ValidAudience = builder.Configuration["JWTSettings:Audience"],
            ValidIssuer = builder.Configuration["JWTSettings:Issuer"],
            ValidateAudience = true,
            ValidateIssuer = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true
        };
        //SignalR hubs JWTToken handling.
        options.Events = new()
        {
            OnMessageReceived = (context) =>
            {
                var token = context.Request.Query["access_token"];
                if(!string.IsNullOrWhiteSpace(token))
                {
                    context.Token = token;
                }
                return Task.CompletedTask;
            }
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddScoped<APIKeyAuthorizationFilter>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("WebApp", policy =>
    {
        policy.WithOrigins(builder.Configuration.GetSection("AllowedOrigins").Get<string[]>())
            .AllowCredentials()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddSignalR();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
    {
        BearerFormat = "JWT",
        Description = "JWT Token.",
        In = ParameterLocation.Header,
        Scheme = "Bearer",
        Type = SecuritySchemeType.Http
    });

    options.AddSecurityDefinition("APIKey", new OpenApiSecurityScheme()
    {
        Description = "API Key",
        In = ParameterLocation.Header,
        Name = GlobalConstants.API_KEY_HEADER,
        Scheme = "APIKey",
        Type = SecuritySchemeType.ApiKey
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement()
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = [],
        [new OpenApiSecuritySchemeReference("APIKey", document)] = []
    });
});

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("Database"));
});
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("CacheServer");
});

builder.Services.AddSingleton<IConnectionFactory, ConnectionFactory>((serviceProvider) => new()
{
    HostName = builder.Configuration["Broker:HostName"],
    Password = builder.Configuration["Broker:Password"],
    Port = int.Parse(builder.Configuration["Broker:Port"]),
    UserName = builder.Configuration["Broker:UserName"]
});
builder.Services.AddScoped<IAggregatedMachineDatasService, AggregatedMachineDatasService>();
builder.Services.AddScoped<IJWTService, JWTService>();
builder.Services.AddScoped<IMachinesService, MachinesService>();
builder.Services.AddScoped<IMachineDatasService, MachineDatasService>();
builder.Services.AddScoped<IMachineDataValueTypesToCheckRepository, MachineDataValueTypesToCheckRepository>();
builder.Services.AddScoped<IQueueMachineChangesSender, QueueMachineChangesSender>();
builder.Services.AddScoped<IAggregatedMachineDatasRepository, AggregatedMachineDatasRepository>();
builder.Services.AddScoped<IMachinesRepository, MachinesRepository>();
builder.Services.AddScoped<IMachineDatasRepository, MachineDatasRepository>();
builder.Services.AddScoped<IMachineDataValueTypesToCheckService, MachineDataValueTypesToCheckService>();

var app = builder.Build();

if(!app.Environment.IsDevelopment())
{
    app.UseHsts();
    app.UseHttpsRedirection();
}
app.UseCors("WebApp");
app.UseAuthentication();
app.UseAuthorization();
if(app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.ApplyMigrations();
}
app.MapControllers();
app.MapHub<LatestAggregatedMachineDatasHub>("/hubs/latestAggregatedMachineDatas");
app.MapHub<MachinesManagementHub>("/hubs/machinesManagement");

app.Run();