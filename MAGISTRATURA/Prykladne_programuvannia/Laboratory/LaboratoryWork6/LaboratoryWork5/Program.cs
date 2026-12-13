using LaboratoryWork5.Components;
using LaboratoryWork5.Mqtt;
using MQTTnet;
using System.Text;
using System.Text.Json;

Console.OutputEncoding = Encoding.UTF8;

GrainStorageControlSystem system = new GrainStorageControlSystem();

Console.WriteLine("=== АВТОМАТИЗОВАНА СИСТЕМА ЗБЕРІГАННЯ ЗЕРНА ===");
Console.WriteLine();

// Конфігурація MQTT-тем сенсорів
SensorConfiguration[] sensors =
[
    new SensorConfiguration(
        "Температура зерна",
        "grainstorage/1/sensors/temperature",
        "C",
        () => system.TemperatureSensor.Temperature),

    new SensorConfiguration(
        "Вологість зерна",
        "grainstorage/1/sensors/humidity",
        "%",
        () => system.HumiditySensor.Humidity),

    new SensorConfiguration(
        "Рівень зерна",
        "grainstorage/1/sensors/level",
        "%",
        () => system.LevelSensor.Level)
];

// Створення MQTT-клієнта
var factory = new MqttClientFactory();
using var mqttClient = factory.CreateMqttClient();

var options = new MqttClientOptionsBuilder()
    .WithTcpServer("127.0.0.1", 1883)
    .Build();

await mqttClient.ConnectAsync(options);

Console.WriteLine("Підключено до MQTT-брокера.");
Console.WriteLine();

// Цикл роботи симулятора
bool? publishedFanState = null;
bool? publishedConveyorState = null;

// Початковий стан зерносховища
system.TemperatureSensor.SetTemperature(31.0);
system.HumiditySensor.SetHumidity(15.5);
system.LevelSensor.SetLevel(85.0);

for (int iteration = 1; ; iteration++)
{
    Console.WriteLine($"Ітерація {iteration}");

    // Моделювання поточних показань сенсорів
    system.TemperatureSensor.SetTemperature(
        Math.Round(5 + Random.Shared.NextDouble() * 30, 2));

    system.HumiditySensor.SetHumidity(
        Math.Round(10 + Random.Shared.NextDouble() * 10, 2));

    system.LevelSensor.SetLevel(
        Math.Round(Random.Shared.NextDouble() * 100, 2));

    // Автоматичне керування системою

    bool previousFanState = system.AerationFan.IsOn;

    system.AutomaticControl();

    if (previousFanState != system.AerationFan.IsOn)
    {
        Console.WriteLine(
            system.AerationFan.IsOn
                ? "AerationFan turned on."
                : "AerationFan turned off.");
    }

    if (publishedFanState != system.AerationFan.IsOn)
    {
        bool isOn = system.AerationFan.IsOn;

        string reason = publishedFanState is null
            ? "initial state"
            : $"Temperature = {system.TemperatureSensor.Temperature:F2} C, " +
              $"Humidity = {system.HumiditySensor.Humidity:F2} %";

        string payload = JsonSerializer.Serialize(new
        {
            isOn,
            reason,
            changedAtUtc = DateTimeOffset.UtcNow
        });

        var message = new MqttApplicationMessageBuilder()
            .WithTopic("grainstorage/1/actuators/aeration/state")
            .WithPayload(payload)
            .WithRetainFlag()
            .Build();

        await mqttClient.PublishAsync(message);

        publishedFanState = isOn;

        Console.WriteLine(
            $"Published grainstorage/1/actuators/aeration/state -> {payload}");
    }

    // Публікація стану розвантажувального транспортера
    if (publishedConveyorState != system.UnloadingConveyor.IsOn)
    {
        bool isOn = system.UnloadingConveyor.IsOn;

        string reason = publishedConveyorState is null
            ? "initial state"
            : $"Grain level = {system.LevelSensor.Level:F2} %";

        string conveyorPayload = JsonSerializer.Serialize(new
        {
            isOn,
            reason,
            changedAtUtc = DateTimeOffset.UtcNow
        });

        var conveyorMessage = new MqttApplicationMessageBuilder()
            .WithTopic("grainstorage/1/actuators/unloading/state")
            .WithPayload(conveyorPayload)
            .WithRetainFlag()
            .Build();

        await mqttClient.PublishAsync(conveyorMessage);

        publishedConveyorState = isOn;

        Console.WriteLine(
            $"Published grainstorage/1/actuators/unloading/state -> {conveyorPayload}");
    }

    // Публікація показань усіх сенсорів
    foreach (var sensor in sensors)
    {
        await PublishSensorReadingAsync(mqttClient, sensor);
    }

    Console.WriteLine();

    await Task.Delay(TimeSpan.FromSeconds(2));
}

await mqttClient.DisconnectAsync();

Console.WriteLine("Відключено від MQTT-брокера.");

static async Task PublishSensorReadingAsync(
    IMqttClient mqttClient,
    SensorConfiguration sensor)
{
    string payload = JsonSerializer.Serialize(new
    {
        value = Math.Round(sensor.GetValue(), 2),
        unit = sensor.Unit,
        measuredAtUtc = DateTimeOffset.UtcNow
    });

    var message = new MqttApplicationMessageBuilder()
        .WithTopic(sensor.Topic)
        .WithPayload(payload)
        .Build();

    await mqttClient.PublishAsync(message);

    Console.WriteLine(
        $"Published {sensor.Topic} -> {payload}");
}
