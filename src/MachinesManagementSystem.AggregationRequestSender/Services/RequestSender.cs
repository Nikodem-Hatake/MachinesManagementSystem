using MachinesManagementSystem.AggregationRequestSender.ServiceContracts;
using MachinesManagementSystem.Shared;

namespace MachinesManagementSystem.AggregationRequestSender.Services;

public class RequestSender(IConfiguration configuration, ILogger<RequestSender> logger) : IRequestSender
{
    private const int MILLISECONDS_TO_WAIT_FOR_ANOTHER_REQUEST_ATTEMPT = 15000;
    private const int MAX_MINUTES_TO_TRY_SENDING_REQUEST = 2;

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

    private async Task<bool> SendRequest()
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
            return true;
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
        return false;
    }

    public async Task StartSendingRequests(CancellationToken cancellationToken)
    {
        var nextAggregationDateTime = GetNextAggregationDateTime();
        while(!cancellationToken.IsCancellationRequested)
        {
            logger.LogInformation("Waiting for aggregation request until {dateTime}", nextAggregationDateTime
                .ToString(GlobalConstants.AGGREGATED_MACHINE_DATA_DATE_TIME_FORMAT));

            await Task.Delay(TimeSpan.FromTicks(Math.Max(nextAggregationDateTime.Ticks 
                - DateTime.UtcNow.Ticks, 0)), cancellationToken);
            if(await SendRequest())
            {
                nextAggregationDateTime = GetNextAggregationDateTime();
            }
            else
            {
                await Task.Delay(MILLISECONDS_TO_WAIT_FOR_ANOTHER_REQUEST_ATTEMPT);
                if((DateTime.UtcNow - nextAggregationDateTime).TotalMinutes > 
                    MAX_MINUTES_TO_TRY_SENDING_REQUEST)
                {
                    nextAggregationDateTime = GetNextAggregationDateTime();
                }
            }
        }
    }
}