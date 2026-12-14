using MachinesManagementSystem.DataAdder.Enums;
using MachinesManagementSystem.DataAdder.ServiceContracts;
using MachinesManagementSystem.DataAdder.SqLite;
using MachinesManagementSystem.Shared;
using Microsoft.EntityFrameworkCore;
using System.Net.Mime;
using System.Text;

namespace MachinesManagementSystem.DataAdder.Services;

public class SqLiteDatabaseService(IDbContextFactory<SqLiteDbContext> dbContextFactory, 
    IHttpClientFactory httpClientFactory, IConfiguration configuration,
    ILogger<SqLiteDatabaseService> logger) : ISqLiteDatabaseService
{
    private const int HOW_MANY_UNSENDED_REQUESTS_TO_TAKE_PER_ITERATION = 100;

    public async Task AddUnsendedRequest(string endpoint, string JSONObject)
    {
        try
        {
            using var dbContext = await dbContextFactory.CreateDbContextAsync();
            await dbContext.UnsendedRequests.AddAsync(new()
            {
                Endpoint = endpoint switch
                {
                    "/api/machineDatas" => Endpoint.postMachineDatas,
                    _ => Endpoint.putMachineChanges
                },
                Id = Guid.NewGuid(),
                JSONObject = JSONObject
            });
            await dbContext.SaveChangesAsync();
        }
        catch(Exception e)
        {
            logger.LogError("Exception was thrown when adding unsended request to SQLite: {exception}", e.Message);
        }
    }

    public void EnsureDatabaseCreated()
    {
        using var dbContext = dbContextFactory.CreateDbContext();
        dbContext.Database.EnsureCreated();
    }

    public async Task SendUnsendedRequests()
    {
        try
        {
            using var dbContext = await dbContextFactory.CreateDbContextAsync();
            var unsendedRequestsCount = await dbContext.UnsendedRequests.CountAsync();
            int unsendedRequestsUnsended = 0;

            for (int i = 0; i < (unsendedRequestsCount / HOW_MANY_UNSENDED_REQUESTS_TO_TAKE_PER_ITERATION) + 1; ++i)
            {
                var unsendedRequests = await dbContext.UnsendedRequests
                    .Skip(unsendedRequestsUnsended)
                    .Take(HOW_MANY_UNSENDED_REQUESTS_TO_TAKE_PER_ITERATION)
                    .ToListAsync();

                foreach(var unsendedRequest in unsendedRequests)
                {
                    if(await SendUnsendedRequestToWebAPI(unsendedRequest))
                    {
                        dbContext.UnsendedRequests.Remove(unsendedRequest);
                    }
                    else
                    {
                        ++unsendedRequestsUnsended;
                    }
                }

                await dbContext.SaveChangesAsync();
            }
        }
        catch(Exception e)
        {
            logger.LogError("Exception was thrown when sending unsended request to WebAPI: {exception}", e.Message);
        }
    }

    private async Task<bool> SendUnsendedRequestToWebAPI(UnsendedRequest unsendedRequest)
    {
        logger.LogInformation("Sending unsended request to WebAPI");
        using var client = httpClientFactory.CreateClient("WebAPI");
        HttpRequestMessage request = unsendedRequest.Endpoint switch
        {
            Endpoint.postMachineDatas => new(HttpMethod.Post, "/api/machineDatas"),
            Endpoint.putMachineChanges => new(HttpMethod.Put, "/api/machines/connectionUpdate")
        };
        request.Content = new StringContent(unsendedRequest.JSONObject, Encoding.UTF8,
            MediaTypeNames.Application.Json);
        request.Headers.Add(GlobalConstants.API_KEY_HEADER, configuration.GetConnectionString("APIKey"));

        try
        {
            var response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            return true;

        }
        catch(Exception e)
        {
            logger.LogError("Exception was thrown when sending unsended request to WebAPI: {exception}", e.Message);
        }

        return false;
    }
}