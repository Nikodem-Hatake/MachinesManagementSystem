using MachinesManagementSystem.DataAdder.ServiceContracts;
using MachinesManagementSystem.Shared;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Net.Mime;
using System.Text;

namespace MachinesManagementSystem.DataAdder.Services;

public class DataAdderToAPI(IHttpClientFactory httpClientFactory, ILogger<DataAdderToAPI> logger, 
    IConfiguration configuration, ISqLiteDatabaseService sqLiteDatabaseService) : IDataAdderToAPI
{
    public IChannel MachineChangesChannel { private get; set; }
    public IChannel MachineDatasChannel { private get; set; }

    public async Task AddMachineChanges(object obj, BasicDeliverEventArgs eventArgs)
    {
        await SendDataToAPI(eventArgs, HttpMethod.Put, "/api/machines/connectionUpdate", MachineChangesChannel);
    }

    public async Task AddMachineData(object obj, BasicDeliverEventArgs eventArgs)
    {
        await SendDataToAPI(eventArgs, HttpMethod.Post, "/api/machineDatas", MachineDatasChannel);
    }

    private async Task SendDataToAPI(BasicDeliverEventArgs eventArgs, HttpMethod httpMethod,
        string endpoint, IChannel channel)
    {
        logger.LogInformation("Data recieved from queue at {datetime} and is being sended on {endpoint}",
            DateTime.UtcNow, endpoint);
        var client = httpClientFactory.CreateClient("WebAPI");
        var request = new HttpRequestMessage(httpMethod, endpoint);
        request.Headers.Add(GlobalConstants.API_KEY_HEADER, configuration.GetConnectionString("APIKey"));
        var data = Encoding.UTF8.GetString(eventArgs.Body.ToArray());
        request.Content = new StringContent(data, Encoding.UTF8, MediaTypeNames.Application.Json);

        try
        {
            var response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            await channel.BasicAckAsync(eventArgs.DeliveryTag, false);
        }
        catch(HttpRequestException e)
        {
            await sqLiteDatabaseService.AddUnsendedRequest(endpoint, data);
            logger.LogError("Http exception occured when sendind request to {endpoint} with status code: {statusCode}",
                endpoint, e.StatusCode);
        }
        catch(Exception e)
        {
            await sqLiteDatabaseService.AddUnsendedRequest(endpoint, data);
            logger.LogError("Exception occured when sendind request to {endpoint} : {exception}",
                endpoint, e.Message);
        }
    }
}