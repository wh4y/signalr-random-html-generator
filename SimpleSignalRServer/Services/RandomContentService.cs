using Microsoft.AspNetCore.SignalR;
using SimpleSignalRServer.Hubs;

namespace SimpleSignalRServer.Services
{
    public class RandomContentService : BackgroundService
    {
        private readonly IHubContext<ContentHub> _hubContext;
        private readonly ILogger<RandomContentService> _logger;

        public RandomContentService(IHubContext<ContentHub> hubContext, ILogger<RandomContentService> logger)
        {
            _hubContext = hubContext;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Random Content Service started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var htmlContent = HtmlContentGenerator.GenerateRandomHtml();
                    
                    await _hubContext.Clients.All.SendAsync("UpdateSupportContent", htmlContent, stoppingToken);
                    
                    _logger.LogInformation("Sent random HTML content to all clients at {Time}", DateTime.Now);
                    
                    // Wait 2-3 seconds before sending next content
                    var delay = Random.Shared.Next(2000, 4000);
                    await Task.Delay(delay, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    // Expected when cancellation is requested
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred while sending random content");
                    await Task.Delay(5000, stoppingToken); // Wait 5 seconds before retrying
                }
            }

            _logger.LogInformation("Random Content Service stopped.");
        }
    }
}


