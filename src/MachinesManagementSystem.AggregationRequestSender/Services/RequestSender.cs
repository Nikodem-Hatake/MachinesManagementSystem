using MachinesManagementSystem.AggregationRequestSender.ServiceContracts;
using MachinesManagementSystem.Shared;

namespace MachinesManagementSystem.AggregationRequestSender.Services;

public class RequestSender(IConfiguration configuration, ILogger<RequestSender> logger) : IRequestSender
{
    private DateTime GetNextAggregationDateTime()
    {
        var nextAggregationDateTime = DateTime.ParseExact(DateTime.UtcNow.ToString
                (GlobalConstants.AGGREGATED_MACHINE_DATA_DATE_TIME_FORMAT),
                GlobalConstants.AGGREGATED_MACHINE_DATA_DATE_TIME_FORMAT, null);
        if(nextAggregationDateTime.Minute % 2 == 0)
        {
            nextAggregationDateTime = nextAggregationDateTime.AddMinutes(2);
        }
        else
        {
            nextAggregationDateTime = nextAggregationDateTime.AddMinutes(1);
        }
        return nextAggregationDateTime;
    }

    private async Task SendRequest()
    {
        logger.LogInformation("Sending latest aggregation request");
        using var client = new HttpClient();
        var request = new HttpRequestMessage(HttpMethod.Get, configuration.GetConnectionString("WebAPI")
            + "/api/aggregatedMachineDatas/latest/forService");
        request.Headers.Add(GlobalConstants.API_KEY_HEADER, configuration["APIKey"]);

        try
        {
            var response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            logger.LogInformation("Latest aggregation request sended successfully");
        }
        catch(HttpRequestException e)
        {
            logger.LogError("HTTP exception was thrown when sending latest aggregation request with status code {statusCode} : {exception}",
                e.StatusCode, e.Message);
        }
        catch(Exception e)
        {
            logger.LogError("Exception was thrown when sending latest aggregation request: {exception}",
                e.Message);
        }
    }

    public async Task StartSendingRequests(CancellationToken cancellationToken)
    {
        while(!cancellationToken.IsCancellationRequested)
        {
            var nextAggregationDateTime = GetNextAggregationDateTime();
            logger.LogInformation("Waiting for aggregation request until {dateTime}", nextAggregationDateTime
                .ToString(GlobalConstants.AGGREGATED_MACHINE_DATA_DATE_TIME_FORMAT));

            await Task.Delay(TimeSpan.FromTicks(Math.Max(nextAggregationDateTime.Ticks 
                - DateTime.UtcNow.Ticks, 0)), cancellationToken);
            await SendRequest();
        }
    }
}