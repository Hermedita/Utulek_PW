using Shelter_Hervas.Application.Abstraction;

namespace Shelter_Hervas.Web.BackgroundJobs;

public class RequestStatusBackground : BackgroundService
{
    private static readonly TimeSpan CheckInterval = TimeSpan.FromHours(12);
    private static readonly TimeSpan ResetAfter = TimeSpan.FromHours(72);
 
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<RequestStatusBackground> _logger;
 
    public RequestStatusBackground(IServiceScopeFactory scopeFactory, ILogger<RequestStatusBackground> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }
 
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var service = scope.ServiceProvider.GetRequiredService<IAdoptionRequestService>();
                var reset = await service.ResetExpiredRequestStatuses(ResetAfter, stoppingToken);
 
                if (reset > 0){_logger.LogInformation("Stav RequestStatusu = NotRequested.");}
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested){break;}
            catch (Exception ex){_logger.LogError(ex, "Reset RequestStatusu selhal.");}
 
            try{await Task.Delay(CheckInterval, stoppingToken);}
            catch (OperationCanceledException){break;}
        }
    }
    
}