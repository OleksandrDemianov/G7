using MQTTnet;
using MQTTnet.Protocol;
using System.Text.Json;

namespace GrainStorageScada.Web.Services
{
    public class MqttCommandService
    {
        private readonly IConfiguration _config;

        public MqttCommandService(IConfiguration config)
        {
            _config = config;
        }

        // Керування вентилятором аерації
        public Task SendAerationCommandAsync(string command)
        {
            return SendCommandAsync("aeration", command);
        }

        // Керування розвантажувальним транспортером
        public Task SendUnloadingCommandAsync(string command)
        {
            return SendCommandAsync("unloading", command);
        }

        // Керування засувкою розвантаження
        public Task SendUnloadingGateCommandAsync(string command)
        {
            return SendCommandAsync("unloading-gate", command);
        }

        // Керування засувкою завантаження
        public Task SendLoadingGateCommandAsync(string command)
        {
            return SendCommandAsync("loading-gate", command);
        }

        // Керування системою аспірації
        public Task SendAspirationCommandAsync(string command)
        {
            return SendCommandAsync("aspiration", command);
        }

        // Керування транспортером 2
        public Task SendConveyor2CommandAsync(string command)
        {
            return SendCommandAsync("conveyor-2", command);
        }

        // Керування норією
        public Task SendNoriaCommandAsync(string command)
        {
            return SendCommandAsync("noria", command);
        }

        // Керування завантажувальним транспортером
        public Task SendLoadingConveyorCommandAsync(string command)
        {
            return SendCommandAsync("loading-conveyor", command);
        }

        // Керування дозатором
        public Task SendDoserCommandAsync(string command)
        {
            return SendCommandAsync("doser", command);
        }

        // Керування транспортером 1
        public Task SendConveyor1CommandAsync(string command)
        {
            return SendCommandAsync("conveyor-1", command);
        }


        // Поповнення приймального бункера
        public Task SendIntakeRefillCommandAsync()
        {
            return SendCommandAsync("intake", "refill");
        }

        // Очищення пилозбірника
        public Task SendDustCollectorCleanCommandAsync()
        {
            return SendCommandAsync("dust-collector", "clean");
        }

        // Керування пожежною сигналізацією
        public Task SendFireAlarmCommandAsync(string command)
        {
            return SendCommandAsync("fire-alarm", command);
        }

        // Загальне перемикання режиму керування
        public Task SendAllModesCommandAsync(string command)
        {
            return SendCommandAsync("all-modes", command);
        }

        // Загальний метод відправлення MQTT-команд
        private async Task SendCommandAsync(
            string equipment,
            string command)
        {
            var factory = new MqttClientFactory();

            using var client = factory.CreateMqttClient();

            var options = new MqttClientOptionsBuilder()
                .WithTcpServer(
                    _config["Mqtt:Host"],
                    _config.GetValue<int>("Mqtt:Port"))
                .Build();

            await client.ConnectAsync(options);

            string payload = JsonSerializer.Serialize(new
            {
                command
            });

            var message = new MqttApplicationMessageBuilder()
                .WithTopic($"grainstorage/1/commands/{equipment}")
                .WithPayload(payload)
                .WithQualityOfServiceLevel(
                    MqttQualityOfServiceLevel.AtLeastOnce)
                .WithRetainFlag(false)
                .Build();

            await client.PublishAsync(message);

            await client.DisconnectAsync();
        }
    }
}
