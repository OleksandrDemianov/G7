using Microsoft.Extensions.Options;

namespace GrainStorageScada.Web.Notifications
{
    public class TelegramChannel : INotificationChannel
    {
        private readonly IHttpClientFactory _factory;
        private readonly TelegramOptions _options;
        private readonly ILogger<TelegramChannel> _logger;

        public TelegramChannel(
            IHttpClientFactory factory,
            IOptions<TelegramOptions> options,
            ILogger<TelegramChannel> logger)
        {
            _factory = factory;
            _options = options.Value;
            _logger = logger;
        }

        public string Name => "Telegram";

        public bool IsConfigured =>
            _options.Enabled
            && !string.IsNullOrWhiteSpace(_options.BotToken)
            && !string.IsNullOrWhiteSpace(_options.ChatId);

        public async Task<bool> SendAsync(string message)
        {
            if (!IsConfigured)
            {
                return false;
            }

            try
            {
                string url = "https://api.telegram.org/bot"
                    + _options.BotToken + "/sendMessage";

                var fields = new Dictionary<string, string>
                {
                    ["chat_id"] = _options.ChatId,
                    ["text"] = message
                };

                using var content = new FormUrlEncodedContent(fields);
                using var client = _factory.CreateClient();

                client.Timeout = TimeSpan.FromSeconds(10);

                using var response = await client.PostAsync(url, content);

                if (response.IsSuccessStatusCode)
                {
                    return true;
                }

                _logger.LogWarning(
                    "Telegram відхилив повідомлення: HTTP {Status}",
                    (int)response.StatusCode);

                return false;
            }
            catch (Exception)
            {
                _logger.LogWarning("Telegram недоступний.");
                return false;
            }
        }
    }
}
