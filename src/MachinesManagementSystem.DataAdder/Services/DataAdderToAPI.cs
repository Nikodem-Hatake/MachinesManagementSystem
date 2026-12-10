using MachinesManagementSystem.DataAdder.ServiceContracts;
using MachinesManagementSystem.Shared;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Net.Mime;
using System.Text;

namespace MachinesManagementSystem.DataAdder.Services;

public class DataAdderToAPI(IHttpClientFactory httpClientFactory, ILogger<DataAdderToAPI> logger, 
    IConfiguration configuration) : IDataAdderToAPI
{
    public IChannel MachineChangesChannel { private get; set; }
    public IChannel MachineDatasChannel { private get; set; }

    public async Task AddMachineChanges(object obj, BasicDeliverEventArgs eventArgs)
    {
        await SendDataToAPI(eventArgs, "/api/machines/changes", MachineChangesChannel);
    }

    public async Task AddMachineData(object obj, BasicDeliverEventArgs eventArgs)
    {
        await SendDataToAPI(eventArgs, "/api/machinesDatas", MachineDatasChannel);
    }

    private async Task SendDataToAPI(BasicDeliverEventArgs eventArgs, string endpoint, IChannel channel)
    {
        using var client = httpClientFactory.CreateClient("WebAPI");
        var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
        request.Headers.Add(GlobalConstants.API_KEY_HEADER, configuration.GetConnectionString("APIKey"));

        try
        {
            var data = Encoding.UTF8.GetString(eventArgs.Body.ToArray());
            request.Content = new StringContent(data, Encoding.UTF8, MediaTypeNames.Application.Json);
            var response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            await MachineChangesChannel.BasicAckAsync(eventArgs.DeliveryTag, false);
        }
        catch(HttpRequestException e)
        {
            logger.LogError("Http exception occured when sendind request to {endpoint} with status code: {statusCode}",
                endpoint, e.StatusCode);
        }
        catch(Exception e)
        {
            logger.LogError("Exception occured when sendind request to {endpoint} : {exception}",
                endpoint, e.Message);
        }
    }
}