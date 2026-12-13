using LaboratoryWork5.Components.Models;
using System.Text.Json;
using GrainStorageScada.Web.Models;
using GrainStorageScada.Web.Notifications;
using MQTTnet;

namespace GrainStorageScada.Web.Services
{
    public class MqttListener : BackgroundService
    {
        private static readonly JsonSerializerOptions JsonOptions =
            new() { PropertyNameCaseInsensitive = true };

        private readonly LiveValuesCache _cache;
        private readonly ActuatorStateCache _actuatorCache;
        private readonly AlarmMonitor _alarms;
        private readonly IConfiguration _config;
        private readonly ILogger<MqttListener> _logger;

        public MqttListener(
            LiveValuesCache cache,
            ActuatorStateCache actuatorCache,
            AlarmMonitor alarms,
            IConfiguration config,
            ILogger<MqttListener> logger)
        {
            _cache = cache;
            _actuatorCache = actuatorCache;
            _alarms = alarms;
            _config = config;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            var factory = new MqttClientFactory();

            using var client = factory.CreateMqttClient();

            client.ApplicationMessageReceivedAsync += OnMessageReceivedAsync;

            var options = new MqttClientOptionsBuilder()
                .WithTcpServer(
                    _config["Mqtt:Host"],
                    _config.GetValue<int>("Mqtt:Port"))
                .Build();

            var subscribeOptions = factory
                .CreateSubscribeOptionsBuilder()
                .WithTopicFilter(_config["Mqtt:TopicFilter"]!)
                .WithTopicFilter(_config["Mqtt:ActuatorTopicFilter"]!)
                .Build();

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    if (!client.IsConnected)
                    {
                        await client.ConnectAsync(options, stoppingToken);

                        _logger.LogInformation(
                            "Підключено до MQTT-брокера");

                        await client.SubscribeAsync(
                            subscribeOptions, stoppingToken);

                        _logger.LogInformation(
                            "Підписано на {SensorFilter} та {ActuatorFilter}",
                            _config["Mqtt:TopicFilter"],
                            _config["Mqtt:ActuatorTopicFilter"]);
                    }

                    await Task.Delay(
                        TimeSpan.FromSeconds(5), stoppingToken);
                }
                catch (OperationCanceledException)
                    when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(
                        ex,
                        "MQTT-з'єднання недоступне. Повтор через 5 с");

                    await Task.Delay(
                        TimeSpan.FromSeconds(5), stoppingToken);
                }
            }
        }

        private async Task OnMessageReceivedAsync(
            MqttApplicationMessageReceivedEventArgs e)
        {
            try
            {
                string topic = e.ApplicationMessage.Topic;

                string json =
                    e.ApplicationMessage.ConvertPayloadToString();

                // Обробка станів виконавчих механізмів
                if (topic.Contains("/actuators/"))
                {
                    ActuatorPayload? actuatorPayload =
                        JsonSerializer.Deserialize<ActuatorPayload>(
                            json, JsonOptions);

                    if (actuatorPayload is not null)
                    {
                        _actuatorCache.Update(new ActuatorState
                        {
                            Topic = topic,
                            IsOn = actuatorPayload.IsOn,
                            AutoMode = actuatorPayload.AutoMode,
                            Reason = actuatorPayload.Reason,
                            ChangedAtUtc = actuatorPayload.ChangedAtUtc
                        });
                    }

                    return;
                }

                // Обробка показань датчиків
                MqttPayload? payload =
                    JsonSerializer.Deserialize<MqttPayload>(
                        json, JsonOptions);

                if (payload is not null)
                {
                    var reading = new SensorReading
                    {
                        Topic = topic,
                        Value = payload.Value,
                        Unit = payload.Unit,
                        MeasuredAtUtc = payload.MeasuredAtUtc
                    };

                    _cache.Update(reading);

                    // Перевірка аварійного стану
                    await _alarms.CheckAsync(reading);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex, "Помилка обробки MQTT-повідомлення");
            }
        }

        private class MqttPayload
        {
            public double Value { get; set; }

            public string Unit { get; set; } = "";

            public DateTimeOffset MeasuredAtUtc { get; set; }
        }

        private class ActuatorPayload
        {
            public bool IsOn { get; set; }

            public bool? AutoMode { get; set; }

            public string Reason { get; set; } = "";

            public DateTimeOffset ChangedAtUtc { get; set; }
        }
    }
}
