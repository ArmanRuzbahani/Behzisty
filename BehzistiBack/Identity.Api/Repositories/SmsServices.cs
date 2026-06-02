
using System.Diagnostics;

namespace Identity.Api.Repositories
{
    public class SmsServices : ISmsService
    {
        private readonly ILogger<SmsServices> _logger;

        public SmsServices(ILogger<SmsServices> logger)
        {
            _logger = logger;
        }

        public Task SendAsync(string mobile, string code)
        {
            Debug.WriteLine($"کد تایید: {code} برای موبایل: {mobile}");
            //_logger.LogInformation("کد تایید برای {Mobile}: {Code}", mobile, code);
            //Console.WriteLine($"کد تایید: {code}");

            return Task.CompletedTask;
        }
    }
}
