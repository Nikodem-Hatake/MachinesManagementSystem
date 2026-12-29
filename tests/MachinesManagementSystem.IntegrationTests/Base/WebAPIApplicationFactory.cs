using MachinesManagementSystem.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;
using Testcontainers.RabbitMq;
using Testcontainers.Redis;

namespace MachinesManagementSystem.IntegrationTests.Base;

public class WebAPIApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgreSqlContainer = new PostgreSqlBuilder("postgres:latest")
        .WithDatabase("Machines")
        .WithUsername("postgres")
        .WithPassword("postgres")
        .Build();
    private readonly RabbitMqContainer _rabbitMqContainer = new RabbitMqBuilder("rabbitmq:latest")
        .WithUsername("guest")
        .WithPassword("guest")
        .Build();
    private readonly RedisContainer _redisContainer = new RedisBuilder("eqalpha/keydb:latest").Build();
    public string ValidAPIKey { get; } = Guid.NewGuid().ToString();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("APIKey", ValidAPIKey);
        builder.ConfigureTestServices(services =>
        {
            var descriptor = services.SingleOrDefault(x => x.ServiceType 
                == typeof(IDbContextFactory<ApplicationDbContext>));
            if(descriptor is not null)
            {
                services.Remove(descriptor);
            }
            services.AddDbContextFactory<ApplicationDbContext>(options =>
            {
                options.UseNpgsql(_postgreSqlContainer.GetConnectionString());
            });

            descriptor = services.SingleOrDefault(x => x.ServiceType == typeof(IDistributedCache));
            if(descriptor is not null)
            {
                services.Remove(descriptor);
            }
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = _redisContainer.GetConnectionString();
            });
        });

        builder.UseSetting("Broker:HostName", _rabbitMqContainer.Hostname);
        builder.UseSetting("Broker:Port", _rabbitMqContainer.GetMappedPublicPort(5672).ToString());
        builder.UseSetting("Serilog:WriteTo", "");
    }

    public new async Task DisposeAsync()
    {
        await _postgreSqlContainer.DisposeAsync();
        await _rabbitMqContainer.DisposeAsync();
        await _redisContainer.DisposeAsync();
    }

    public async Task InitializeAsync()
    {
        await _postgreSqlContainer.StartAsync();
        await _rabbitMqContainer.StartAsync();
        await _redisContainer.StartAsync();
    }
}