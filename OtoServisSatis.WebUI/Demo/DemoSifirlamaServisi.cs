namespace OtoServisSatis.WebUI.Demo
{
    /// <summary>Demo verisini her gece Türkiye saatiyle 04.00'te sıfırlar.</summary>
    public class DemoSifirlamaServisi : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IConfiguration _configuration;
        private readonly ILogger<DemoSifirlamaServisi> _logger;

        public DemoSifirlamaServisi(IServiceScopeFactory scopeFactory, IConfiguration configuration, ILogger<DemoSifirlamaServisi> logger)
        {
            _scopeFactory = scopeFactory;
            _configuration = configuration;
            _logger = logger;
        }

        /// <summary>Türkiye UTC+3 olduğu için 04.00, UTC 01.00'e denk gelir.</summary>
        public static TimeSpan SonrakineKalan(DateTime utcSimdi)
        {
            var hedef = utcSimdi.Date.AddHours(1);
            return (hedef > utcSimdi ? hedef : hedef.AddDays(1)) - utcSimdi;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(SonrakineKalan(DateTime.UtcNow), stoppingToken);
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    await DemoVerisi.SifirlaAsync(scope.ServiceProvider, _configuration);
                    _logger.LogInformation("Demo verisi sıfırlandı.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Demo verisi sıfırlanamadı, yarın yeniden denenecek.");
                }
            }
        }
    }
}
