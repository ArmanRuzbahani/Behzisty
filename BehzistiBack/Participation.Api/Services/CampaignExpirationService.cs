using Participation.Application.Contracts;

namespace Participation.Api.Services
{
    public class CampaignExpirationService : BackgroundService
    {
        private readonly IServiceProvider _services;
        private readonly ILogger<CampaignExpirationService> _logger;

        public CampaignExpirationService(IServiceProvider services, ILogger<CampaignExpirationService> logger)
        {
            _services = services;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("CampaignExpirationService started");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _services.CreateScope();
                    var campaignRepository = scope.ServiceProvider.GetRequiredService<ICampaignRepository>();

                    var expiredCampaigns = await campaignRepository.GetExpiredCampaignsAsync();

                    foreach (var campaign in expiredCampaigns)
                    {
                        campaign.IsActive = false;
                        campaign.UpdatedAt = DateTime.Now;
                        await campaignRepository.UpdateCampaign(campaign);
                        _logger.LogInformation($"Campaign {campaign.CampaignID} expired at {DateTime.Now}");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error checking expired campaigns");
                }

                await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
            }
        }
    }
}
