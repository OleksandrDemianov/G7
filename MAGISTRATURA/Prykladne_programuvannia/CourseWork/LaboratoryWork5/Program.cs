using LaboratoryWork5.Components;
using LaboratoryWork5.Mqtt;
using MQTTnet;
using System.Text;
using System.Text.Json;
using System.Collections.Concurrent;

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
        () => system.LevelSensor.Level),

    new SensorConfiguration(
        "Рівень приймального бункера",
        "grainstorage/1/sensors/intake-level",
        "%",
        () => system.IntakeLevelSensor.Level),

    new SensorConfiguration(
        "Заповнення пилозбірника",
        "grainstorage/1/sensors/dust-full",
        "",
        () => system.IsDustCollectorFull ? 1.0 : 0.0),

    new SensorConfiguration(
        "Пожежна сигналізація",
        "grainstorage/1/sensors/fire-alarm",
        "",
        () => system.FireAlarmSystem.IsAlarmActive ? 1.0 : 0.0),

// Пожежний сповіщувач зони 01
    new SensorConfiguration(
        "Пожежний сповіщувач 1",
        "grainstorage/1/sensors/fire-detector-1",
        "",
        () => system.FireAlarmSystem.Detector1Active ? 1.0 : 0.0),

// Пожежний сповіщувач зони 02
    new SensorConfiguration(
        "Пожежний сповіщувач 2",
        "grainstorage/1/sensors/fire-detector-2",
        "",
        () => system.FireAlarmSystem.Detector2Active ? 1.0 : 0.0),

// Пожежний сповіщувач зони 03
new SensorConfiguration(
        "Пожежний сповіщувач 3",
        "grainstorage/1/sensors/fire-detector-3",
        "",
        () => system.FireAlarmSystem.Detector3Active ? 1.0 : 0.0)
];

// Створення MQTT-клієнта
var factory = new MqttClientFactory();
using var mqttClient = factory.CreateMqttClient();

// Черга команд керування від SCADA
var commandQueue = new ConcurrentQueue<string>();

var unloadingCommandQueue = new ConcurrentQueue<string>();
var unloadingGateCommandQueue = new ConcurrentQueue<string>();

// Черга команд керування засувкою завантаження
var loadingGateCommandQueue = new ConcurrentQueue<string>();

// Черга команд керування системою аспірації
var aspirationCommandQueue = new ConcurrentQueue<string>();

// Черга команд керування транспортером 2
var conveyor2CommandQueue = new ConcurrentQueue<string>();

// Черга команд керування норією
var noriaCommandQueue = new ConcurrentQueue<string>();

// Черга команд керування завантажувальним транспортером
var loadingConveyorCommandQueue = new ConcurrentQueue<string>();

// Черга команд керування дозатором
var doserCommandQueue = new ConcurrentQueue<string>();

// Черга команд керування транспортером 1
var conveyor1CommandQueue = new ConcurrentQueue<string>();

// Черга команд поповнення приймального бункера
var intakeCommandQueue = new ConcurrentQueue<string>();

// Черга команд очищення пилозбірника
var dustCollectorCommandQueue = new ConcurrentQueue<string>();

// Черга команд пожежної сигналізації
var fireAlarmCommandQueue = new ConcurrentQueue<string>();

// Черга команд загального режиму керування
var allModesCommandQueue = new ConcurrentQueue<string>();

mqttClient.ApplicationMessageReceivedAsync += e =>
{
    if (e.ApplicationMessage.Topic == "grainstorage/1/commands/aeration")
    {
        commandQueue.Enqueue(
            e.ApplicationMessage.ConvertPayloadToString());
    }

    if (e.ApplicationMessage.Topic == "grainstorage/1/commands/unloading")
    {
        unloadingCommandQueue.Enqueue(
            e.ApplicationMessage.ConvertPayloadToString());
    }

    // Приймання команд засувки розвантаження
    if (e.ApplicationMessage.Topic == "grainstorage/1/commands/unloading-gate")
    {
        unloadingGateCommandQueue.Enqueue(
            e.ApplicationMessage.ConvertPayloadToString());
    }

    // Приймання команд засувки завантаження
    if (e.ApplicationMessage.Topic == "grainstorage/1/commands/loading-gate")
    {
        loadingGateCommandQueue.Enqueue(
            e.ApplicationMessage.ConvertPayloadToString());
    }

    // Приймання команд системи аспірації
    if (e.ApplicationMessage.Topic == "grainstorage/1/commands/aspiration")
    {
        aspirationCommandQueue.Enqueue(
            e.ApplicationMessage.ConvertPayloadToString());
    }

    // Приймання команд транспортера 2
    if (e.ApplicationMessage.Topic == "grainstorage/1/commands/conveyor-2")
    {
        conveyor2CommandQueue.Enqueue(
            e.ApplicationMessage.ConvertPayloadToString());
    }

    // Приймання команд керування норією
    if (e.ApplicationMessage.Topic == "grainstorage/1/commands/noria")
    {
        noriaCommandQueue.Enqueue(
            e.ApplicationMessage.ConvertPayloadToString());
    }
    
    // Приймання команд завантажувального транспортера
    if (e.ApplicationMessage.Topic == "grainstorage/1/commands/loading-conveyor")
    {
        loadingConveyorCommandQueue.Enqueue(
            e.ApplicationMessage.ConvertPayloadToString());
    }
    
    // Приймання команд керування дозатором
    if (e.ApplicationMessage.Topic == "grainstorage/1/commands/doser")
    {
        doserCommandQueue.Enqueue(
            e.ApplicationMessage.ConvertPayloadToString());
    }
    // Приймання команд керування транспортером 1
    if (e.ApplicationMessage.Topic == "grainstorage/1/commands/conveyor-1")
    {
        conveyor1CommandQueue.Enqueue(
            e.ApplicationMessage.ConvertPayloadToString());
    }

    // Приймання команд поповнення бункера
    if (e.ApplicationMessage.Topic == "grainstorage/1/commands/intake")
    {
        intakeCommandQueue.Enqueue(
            e.ApplicationMessage.ConvertPayloadToString());
    }

    // Приймання команд очищення пилозбірника
    if (e.ApplicationMessage.Topic == "grainstorage/1/commands/dust-collector")
    {
        dustCollectorCommandQueue.Enqueue(
            e.ApplicationMessage.ConvertPayloadToString());
    }

    // Приймання команд пожежної сигналізації
    if (e.ApplicationMessage.Topic == "grainstorage/1/commands/fire-alarm")
    {
        fireAlarmCommandQueue.Enqueue(
            e.ApplicationMessage.ConvertPayloadToString());
    }

    // Приймання команд загального режиму
    if (e.ApplicationMessage.Topic == "grainstorage/1/commands/all-modes")
    {
        allModesCommandQueue.Enqueue(
            e.ApplicationMessage.ConvertPayloadToString());
    }

    return Task.CompletedTask;
};
var options = new MqttClientOptionsBuilder()
    .WithTcpServer("127.0.0.1", 1883)
    .Build();

await mqttClient.ConnectAsync(options);

// Підписка на MQTT-топіки команд керування обладнанням
var subscribeOptions = factory
    .CreateSubscribeOptionsBuilder()
    .WithTopicFilter("grainstorage/1/commands/aeration")
    .WithTopicFilter("grainstorage/1/commands/unloading")
    .WithTopicFilter("grainstorage/1/commands/unloading-gate")
    .WithTopicFilter("grainstorage/1/commands/loading-gate")
    .WithTopicFilter("grainstorage/1/commands/aspiration")
    .WithTopicFilter("grainstorage/1/commands/conveyor-2")
    .WithTopicFilter("grainstorage/1/commands/noria")
    .WithTopicFilter("grainstorage/1/commands/loading-conveyor")
    .WithTopicFilter("grainstorage/1/commands/doser")
    .WithTopicFilter("grainstorage/1/commands/conveyor-1")
    .WithTopicFilter("grainstorage/1/commands/intake")
    .WithTopicFilter("grainstorage/1/commands/dust-collector")
    .WithTopicFilter("grainstorage/1/commands/fire-alarm")
    .WithTopicFilter("grainstorage/1/commands/all-modes")
    .Build();

await mqttClient.SubscribeAsync(subscribeOptions);
Console.WriteLine("Підключено до MQTT-брокера.");
Console.WriteLine();

// Цикл роботи симулятора
bool? publishedFanState = null;
bool? publishedFanAutoMode = null;
bool? publishedConveyorState = null;
bool? publishedConveyorAutoMode = null;
// Опублікований стан та режим засувки розвантаження
bool? publishedGateState = null;
bool? publishedGateAutoMode = null;

// Опублікований стан та режим засувки завантаження
bool? publishedLoadingGateState = null;
bool? publishedLoadingGateAutoMode = null;

// Опублікований стан та режим системи аспірації
bool? publishedAspirationState = null;
bool? publishedAspirationAutoMode = null;

// Опублікований стан та режим транспортера 2
bool? publishedConveyor2State = null;
bool? publishedConveyor2AutoMode = null;

// Опублікований стан та режим норії
bool? publishedNoriaState = null;
bool? publishedNoriaAutoMode = null;

// Опублікований стан та режим завантажувального транспортера
bool? publishedLoadingConveyorState = null;
bool? publishedLoadingConveyorAutoMode = null;

// Опублікований стан та режим дозатора
bool? publishedDoserState = null;
bool? publishedDoserAutoMode = null;

// Опублікований стан та режим транспортера 1
bool? publishedConveyor1State = null;
bool? publishedConveyor1AutoMode = null;

// Початковий стан зерносховища
system.TemperatureSensor.SetTemperature(31.0);
system.HumiditySensor.SetHumidity(15.5);
system.LevelSensor.SetLevel(85.0);

// Початковий рівень приймального бункера
system.IntakeLevelSensor.SetLevel(100.0);

for (int iteration = 1; ; iteration++)
{
    Console.WriteLine($"Ітерація {iteration}");

    // Моделювання поточних показань сенсорів
    system.TemperatureSensor.SetTemperature(
        Math.Round(5 + Random.Shared.NextDouble() * 30, 2));

    system.HumiditySensor.SetHumidity(
        Math.Round(10 + Random.Shared.NextDouble() * 10, 2));

    // Автоматичне керування системою

    // Обробка команд керування від SCADA
    while (commandQueue.TryDequeue(out string? command))
    {
        try
        {
            using var document = JsonDocument.Parse(command);

            switch (document.RootElement.GetProperty("command").GetString())
            {
                case "on":
                    system.SetAerationManual(true);
                    break;

                case "off":
                    system.SetAerationManual(false);
                    break;

                case "auto":
                    system.SetAerationAuto();
                    break;

                case "manual":
                    system.SetAerationManual();
                    break;

                default:
                    Console.WriteLine("Невідома команда керування.");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка команди: {ex.Message}");
        }
    }
    // Обробка команд керування транспортером
    while (unloadingCommandQueue.TryDequeue(out string? unloadingCommand))
    {
        try
        {
            using var document = JsonDocument.Parse(unloadingCommand);

            switch (document.RootElement.GetProperty("command").GetString())
            {
                case "on":
                    system.SetUnloadingManual(true);
                    break;

                case "off":
                    system.SetUnloadingManual(false);
                    break;

                case "auto":
                    system.SetUnloadingAuto();
                    break;

                case "manual":
                    system.SetUnloadingManual();
                    break;

                default:
                    Console.WriteLine("Невідома команда транспортера.");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка команди транспортера: {ex.Message}");
        }
    }

    // Обробка команд керування засувкою розвантаження
    while (unloadingGateCommandQueue.TryDequeue(out string? gateCommand))
    {
        try
        {
            using var document = JsonDocument.Parse(gateCommand);

            switch (document.RootElement.GetProperty("command").GetString())
            {
                case "auto":
                    system.SetUnloadingGateAuto();
                    break;

                case "manual":
                    system.SetUnloadingGateManual();
                    break;

                case "on":
                    if (!system.SetUnloadingGateManual(true))
                    {
                        Console.WriteLine("Відкриття засувки заблоковано.");
                    }
                    break;

                case "off":
                    system.SetUnloadingGateManual(false);
                    break;

                default:
                    Console.WriteLine("Невідома команда засувки.");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка команди засувки: {ex.Message}");
        }
    }

    // Обробка команд керування засувкою завантаження
    while (loadingGateCommandQueue.TryDequeue(out string? loadingGateCommand))
    {
        try
        {
            using var document = JsonDocument.Parse(loadingGateCommand);

            switch (document.RootElement.GetProperty("command").GetString())
            {
                case "auto":
                    system.SetLoadingGateAuto();
                    break;

                case "manual":
                    system.SetLoadingGateManual();
                    break;

                case "on":
                    if (!system.SetLoadingGateManual(true))
                    {
                        Console.WriteLine("Відкриття засувки завантаження заблоковано.");
                    }
                    break;

                case "off":
                    system.SetLoadingGateManual(false);
                    break;

                default:
                    Console.WriteLine("Невідома команда засувки завантаження.");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка команди засувки завантаження: {ex.Message}");
        }
    }

    // Обробка команд керування системою аспірації
    while (aspirationCommandQueue.TryDequeue(out string? aspirationCommand))
    {
        try
        {
            using var document = JsonDocument.Parse(aspirationCommand);

            switch (document.RootElement.GetProperty("command").GetString())
            {
                case "auto":
                    system.SetAspirationAuto();
                    break;

                case "manual":
                    system.SetAspirationManual();
                    break;

                case "on":
                    if (!system.SetAspirationManual(true))
                    {
                        Console.WriteLine("Запуск аспірації заблоковано.");
                    }
                    break;

                case "off":
                    system.SetAspirationManual(false);
                    break;

                default:
                    Console.WriteLine("Невідома команда аспірації.");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка команди аспірації: {ex.Message}");
        }
    }

    // Обробка команд керування транспортером 2
    while (conveyor2CommandQueue.TryDequeue(out string? conveyor2Command))
    {
        try
        {
            using var document = JsonDocument.Parse(conveyor2Command);

            switch (document.RootElement.GetProperty("command").GetString())
            {
                case "auto":
                    system.SetConveyor2Auto();
                    break;

                case "manual":
                    system.SetConveyor2Manual();
                    break;

                case "on":
                    if (!system.SetConveyor2Manual(true))
                    {
                        Console.WriteLine("Запуск транспортера 2 заблоковано.");
                    }
                    break;

                case "off":
                    system.SetConveyor2Manual(false);
                    break;

                default:
                    Console.WriteLine("Невідома команда транспортера 2.");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка команди транспортера 2: {ex.Message}");
        }
    }

    // Обробка команд керування завантажувальним транспортером
    while (loadingConveyorCommandQueue.TryDequeue(
        out string? loadingConveyorCommand))
    {
        try
        {
            using var document = JsonDocument.Parse(loadingConveyorCommand);

            switch (document.RootElement.GetProperty("command").GetString())
            {
                case "auto":
                    system.SetLoadingConveyorAuto();
                    break;

                case "manual":
                    system.SetLoadingConveyorManual();
                    break;

                case "on":
                    if (!system.SetLoadingConveyorManual(true))
                    {
                        Console.WriteLine("Запуск завантажувального транспортера заблоковано.");
                    }
                    break;

                case "off":
                    system.SetLoadingConveyorManual(false);
                    break;

                default:
                    Console.WriteLine("Невідома команда завантажувального транспортера.");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка команди завантажувального транспортера: {ex.Message}");
        }
    }

    // Обробка команд керування дозатором
    while (doserCommandQueue.TryDequeue(out string? doserCommand))
    {
        try
        {
            using var document = JsonDocument.Parse(doserCommand);

            switch (document.RootElement.GetProperty("command").GetString())
            {
                case "auto":
                    system.SetDoserAuto();
                    break;

                case "manual":
                    system.SetDoserManual();
                    break;

                case "on":
                    if (!system.SetDoserManual(true))
                    {
                        Console.WriteLine("Відкриття дозатора заблоковано.");
                    }
                    break;

                case "off":
                    system.SetDoserManual(false);
                    break;

                default:
                    Console.WriteLine("Невідома команда дозатора.");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка команди дозатора: {ex.Message}");
        }
    }

    // Обробка команд керування транспортером 1
    while (conveyor1CommandQueue.TryDequeue(out string? conveyor1Command))
    {
        try
        {
            using var document = JsonDocument.Parse(conveyor1Command);

            switch (document.RootElement.GetProperty("command").GetString())
            {
                case "auto":
                    system.SetConveyor1Auto();
                    break;

                case "manual":
                    system.SetConveyor1Manual();
                    break;

                case "on":
                    if (!system.SetConveyor1Manual(true))
                    {
                        Console.WriteLine("Пуск транспортера 1 заблоковано.");
                    }
                    break;

                case "off":
                    system.SetConveyor1Manual(false);
                    break;

                default:
                    Console.WriteLine("Невідома команда транспортера 1.");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка команди транспортера 1: {ex.Message}");
        }
    }

    // Обробка команд поповнення приймального бункера
    while (intakeCommandQueue.TryDequeue(out string? intakeCommand))
    {
        try
        {
            using var document = JsonDocument.Parse(intakeCommand);

            switch (document.RootElement.GetProperty("command").GetString())
            {
                case "refill":
                    if (system.RefillIntakeHopper())
                    {
                        Console.WriteLine("Приймальний бункер поповнено.");
                    }
                    else
                    {
                        Console.WriteLine("Поповнення бункера заблоковано.");
                    }
                    break;

                default:
                    Console.WriteLine("Невідома команда бункера.");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка команди бункера: {ex.Message}");
        }
    }

    // Обробка команд очищення пилозбірника
    while (dustCollectorCommandQueue.TryDequeue(out string? dustCommand))
    {
        try
        {
            using var document = JsonDocument.Parse(dustCommand);

            switch (document.RootElement.GetProperty("command").GetString())
            {
                case "clean":
                    if (system.CleanDustCollector())
                    {
                        Console.WriteLine("Пилозбірник очищено.");
                    }
                    else
                    {
                        Console.WriteLine("Очищення пилозбірника заблоковано.");
                    }
                    break;

                default:
                    Console.WriteLine("Невідома команда пилозбірника.");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка команди пилозбірника: {ex.Message}");
        }
    }

    // Обробка команд пожежної сигналізації
    while (fireAlarmCommandQueue.TryDequeue(out string? fireCommand))
            {
        try
        {
            using var document = JsonDocument.Parse(fireCommand);

            switch (document.RootElement.GetProperty("command").GetString())
            {
                case "alarm":
                    system.FireAlarmSystem.ActivateAlarm();

                    Console.WriteLine("ПОЖЕЖНА ТРИВОГА!");
                    break;

                case "reset":
                    if (system.ResetFireAlarmSafely())
                    {
                        Console.WriteLine("Пожежну тривогу скинуто.");
                        Console.WriteLine("Обладнання переведено у ручний режим.");
                    }
                    else
                    {
                        Console.WriteLine("Пожежна тривога не активна.");
                    }
                    break;

                default:
                    Console.WriteLine("Невідома команда пожежної сигналізації.");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка пожежної сигналізації: {ex.Message}");
        }
    }

    bool previousFanState = system.AerationFan.IsOn;

    // Обробка команд керування норією
    while (noriaCommandQueue.TryDequeue(out string? noriaCommand))
    {
        try
        {
            using var document = JsonDocument.Parse(noriaCommand);

            switch (document.RootElement.GetProperty("command").GetString())
            {
                case "auto":
                    system.SetNoriaAuto();
                    break;

                case "manual":
                    system.SetNoriaManual();
                    break;

                case "on":
                    if (!system.SetNoriaManual(true))
                    {
                        Console.WriteLine("Запуск норії заблоковано.");
                    }
                    break;

                case "off":
                    system.SetNoriaManual(false);
                    break;

                default:
                    Console.WriteLine("Невідома команда норії.");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка команди норії: {ex.Message}");
        }
    }

    // Обробка команд загального режиму керування
    while (allModesCommandQueue.TryDequeue(out string? allModesCommand))
    {
        try
        {
            using var document = JsonDocument.Parse(allModesCommand);

            switch (document.RootElement.GetProperty("command").GetString())
            {
                case "auto":
                    system.SetAllModes(true);
                    break;

                case "manual":
                    system.SetAllModes(false);
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка загального режиму: {ex.Message}");
        }
    }

    system.AutomaticControl();

    // Моделювання рівня зерна в силосі
    double siloLevel = system.LevelSensor.Level;

    // Надходження зерна до силосу
    if (system.Conveyor1.IsRunning &&
        system.DoserGate.IsOpen &&
        system.LoadingConveyor.IsRunning &&
        system.BucketElevator.IsRunning &&
        system.LoadingGate.IsOpen &&
        system.IntakeLevelSensor.Level > 0.0)
    {
        siloLevel += 1.0;
    }

    // Вивантаження зерна із силосу
    if (system.UnloadingGate.IsOpen &&
        system.UnloadingConveyor.IsOn &&
        system.Conveyor2.IsOn)
    {
        siloLevel -= 1.0;
    }

    // Обмеження рівня зерна
    system.LevelSensor.SetLevel(
        Math.Clamp(siloLevel, 0.0, 100.0));

    // Моделювання накопичення пилу
    system.AccumulateDust();

    // Моделювання витрати зерна з приймального бункера
    if (system.Conveyor1.IsRunning)
    {
        double intakeLevel = system.IntakeLevelSensor.Level;

        intakeLevel = Math.Max(0.0, intakeLevel - 2.0);

        system.IntakeLevelSensor.SetLevel(intakeLevel);
    }

    if (previousFanState != system.AerationFan.IsOn)
    {
        Console.WriteLine(
            system.AerationFan.IsOn
                ? "AerationFan turned on."
                : "AerationFan turned off.");
    }

    if (publishedFanState != system.AerationFan.IsOn ||
    publishedFanAutoMode != system.AerationAutoMode)
    {
        bool isOn = system.AerationFan.IsOn;

        string reason = publishedFanState is null
            ? "initial state"
            : $"Temperature = {system.TemperatureSensor.Temperature:F2} C, " +
              $"Humidity = {system.HumiditySensor.Humidity:F2} %";

        string payload = JsonSerializer.Serialize(new
        {
            isOn,
            autoMode = system.AerationAutoMode,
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
        publishedFanAutoMode = system.AerationAutoMode;

        Console.WriteLine(
            $"Published grainstorage/1/actuators/aeration/state -> {payload}");
    }

    // Публікація стану розвантажувального транспортера
    if (publishedConveyorState != system.UnloadingConveyor.IsOn ||
    publishedConveyorAutoMode != system.UnloadingAutoMode)
    {
        bool isOn = system.UnloadingConveyor.IsOn;

        string reason = publishedConveyorState is null
            ? "initial state"
            : $"Grain level = {system.LevelSensor.Level:F2} %";

        string conveyorPayload = JsonSerializer.Serialize(new
        {
            isOn,
            autoMode = system.UnloadingAutoMode,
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
        publishedConveyorAutoMode = system.UnloadingAutoMode;

        Console.WriteLine(
            $"Published grainstorage/1/actuators/unloading/state -> {conveyorPayload}");
    }

    // Публікація стану засувки розвантаження
    if (publishedGateState != system.UnloadingGate.IsOpen ||
    publishedGateAutoMode != system.UnloadingGateAutoMode)
    {
        bool isOn = system.UnloadingGate.IsOpen;

        string gatePayload = JsonSerializer.Serialize(new
        {
            isOn,
            autoMode = system.UnloadingGateAutoMode,
            reason = system.UnloadingGateAutoMode
        ? "Автоматичне керування засувкою"
        : "Ручне керування засувкою",
            changedAtUtc = DateTimeOffset.UtcNow
        });

        var gateMessage = new MqttApplicationMessageBuilder()
            .WithTopic("grainstorage/1/actuators/unloading-gate/state")
            .WithPayload(gatePayload)
            .WithRetainFlag()
            .Build();

        await mqttClient.PublishAsync(gateMessage);

        publishedGateState = isOn;
        publishedGateAutoMode = system.UnloadingGateAutoMode;

        Console.WriteLine(
            $"Published unloading-gate/state -> {gatePayload}");
    }

    // Публікація стану та режиму засувки завантаження
    if (publishedLoadingGateState != system.LoadingGate.IsOpen ||
        publishedLoadingGateAutoMode != system.LoadingGateAutoMode)
    {
        bool isOn = system.LoadingGate.IsOpen;

        string loadingGatePayload = JsonSerializer.Serialize(new
        {
            isOn,
            autoMode = system.LoadingGateAutoMode,
            reason = system.LoadingGateAutoMode
                ? "Автоматичне керування засувкою завантаження"
                : "Ручне керування засувкою завантаження",
            changedAtUtc = DateTimeOffset.UtcNow
        });

        var loadingGateMessage = new MqttApplicationMessageBuilder()
            .WithTopic("grainstorage/1/actuators/loading-gate/state")
            .WithPayload(loadingGatePayload)
            .WithRetainFlag()
            .Build();

        await mqttClient.PublishAsync(loadingGateMessage);

        publishedLoadingGateState = isOn;
        publishedLoadingGateAutoMode = system.LoadingGateAutoMode;

        Console.WriteLine(
            $"Published loading-gate/state -> {loadingGatePayload}");
    }

    // Публікація стану та режиму системи аспірації
    if (publishedAspirationState != system.AspirationSystem.IsOn ||
        publishedAspirationAutoMode != system.AspirationAutoMode)
    {
        bool isOn = system.AspirationSystem.IsOn;

        string aspirationPayload = JsonSerializer.Serialize(new
        {
            isOn,
            autoMode = system.AspirationAutoMode,
            reason = system.AspirationAutoMode
                ? "Автоматичне керування аспірацією"
                : "Ручне керування аспірацією",
            changedAtUtc = DateTimeOffset.UtcNow
        });

        var aspirationMessage = new MqttApplicationMessageBuilder()
            .WithTopic("grainstorage/1/actuators/aspiration/state")
            .WithPayload(aspirationPayload)
            .WithRetainFlag()
            .Build();

        await mqttClient.PublishAsync(aspirationMessage);

        publishedAspirationState = isOn;
        publishedAspirationAutoMode = system.AspirationAutoMode;

        Console.WriteLine(
            $"Published aspiration/state -> {aspirationPayload}");
    }

   
    // Публікація стану та режиму транспортера 2
    if (publishedConveyor2State != system.Conveyor2.IsOn ||
        publishedConveyor2AutoMode != system.Conveyor2AutoMode)
    {
        bool isOn = system.Conveyor2.IsOn;

        string conveyor2Payload = JsonSerializer.Serialize(new
        {
            isOn,
            autoMode = system.Conveyor2AutoMode,
            reason = system.Conveyor2AutoMode
                ? "Автоматичне керування транспортером 2"
                : "Ручне керування транспортером 2",
            changedAtUtc = DateTimeOffset.UtcNow
        });

        var conveyor2Message = new MqttApplicationMessageBuilder()
            .WithTopic("grainstorage/1/actuators/conveyor-2/state")
            .WithPayload(conveyor2Payload)
            .WithRetainFlag()
            .Build();

        await mqttClient.PublishAsync(conveyor2Message);

        publishedConveyor2State = isOn;
        publishedConveyor2AutoMode = system.Conveyor2AutoMode;

        Console.WriteLine(
            $"Published conveyor-2/state -> {conveyor2Payload}");
    }

    // Публікація стану та режиму норії
    if (publishedNoriaState != system.BucketElevator.IsRunning ||
        publishedNoriaAutoMode != system.NoriaAutoMode)
    {
        bool isOn = system.BucketElevator.IsRunning;

        string noriaPayload = JsonSerializer.Serialize(new
        {
            isOn,
            autoMode = system.NoriaAutoMode,
            reason = system.NoriaAutoMode
                ? "Автоматичне керування норією"
                : "Ручне керування норією",
            changedAtUtc = DateTimeOffset.UtcNow
        });

        var noriaMessage = new MqttApplicationMessageBuilder()
            .WithTopic("grainstorage/1/actuators/noria/state")
            .WithPayload(noriaPayload)
            .WithRetainFlag()
            .Build();

        await mqttClient.PublishAsync(noriaMessage);

        publishedNoriaState = isOn;
        publishedNoriaAutoMode = system.NoriaAutoMode;

        Console.WriteLine(
            $"Published noria/state -> {noriaPayload}");
    }

    // Публікація стану та режиму завантажувального транспортера
    if (publishedLoadingConveyorState != system.LoadingConveyor.IsRunning ||
        publishedLoadingConveyorAutoMode != system.LoadingConveyorAutoMode)
    {
        bool isOn = system.LoadingConveyor.IsRunning;

        string loadingConveyorPayload = JsonSerializer.Serialize(new
        {
            isOn,
            autoMode = system.LoadingConveyorAutoMode,
            reason = system.LoadingConveyorAutoMode
                ? "Автоматичне керування завантажувальним транспортером"
                : "Ручне керування завантажувальним транспортером",
            changedAtUtc = DateTimeOffset.UtcNow
        });

        var loadingConveyorMessage = new MqttApplicationMessageBuilder()
            .WithTopic("grainstorage/1/actuators/loading-conveyor/state")
            .WithPayload(loadingConveyorPayload)
            .WithRetainFlag()
            .Build();

        await mqttClient.PublishAsync(loadingConveyorMessage);

        publishedLoadingConveyorState = isOn;
        publishedLoadingConveyorAutoMode = system.LoadingConveyorAutoMode;

        Console.WriteLine(
            $"Published loading-conveyor/state -> {loadingConveyorPayload}");
    }

    // Публікація стану та режиму дозатора
    if (publishedDoserState != system.DoserGate.IsOpen ||
        publishedDoserAutoMode != system.DoserAutoMode)
    {
        bool isOn = system.DoserGate.IsOpen;

        string doserPayload = JsonSerializer.Serialize(new
        {
            isOn,
            autoMode = system.DoserAutoMode,
            reason = system.DoserAutoMode
                ? "Автоматичне керування дозатором"
                : "Ручне керування дозатором",
            changedAtUtc = DateTimeOffset.UtcNow
        });

        var doserMessage = new MqttApplicationMessageBuilder()
            .WithTopic("grainstorage/1/actuators/doser/state")
            .WithPayload(doserPayload)
            .WithRetainFlag()
            .Build();

        await mqttClient.PublishAsync(doserMessage);

        publishedDoserState = isOn;
        publishedDoserAutoMode = system.DoserAutoMode;

        Console.WriteLine(
            $"Published doser/state -> {doserPayload}");
    }

    // Публікація стану та режиму транспортера 1
    if (publishedConveyor1State != system.Conveyor1.IsRunning ||
        publishedConveyor1AutoMode != system.Conveyor1AutoMode)
    {
        bool isOn = system.Conveyor1.IsRunning;

        string conveyor1Payload = JsonSerializer.Serialize(new
        {
            isOn,
            autoMode = system.Conveyor1AutoMode,
            reason = system.Conveyor1AutoMode
                ? "Автоматичне керування транспортером 1"
                : "Ручне керування транспортером 1",
            changedAtUtc = DateTimeOffset.UtcNow
        });

        var conveyor1Message = new MqttApplicationMessageBuilder()
            .WithTopic("grainstorage/1/actuators/conveyor-1/state")
            .WithPayload(conveyor1Payload)
            .WithRetainFlag()
            .Build();

        await mqttClient.PublishAsync(conveyor1Message);

        publishedConveyor1State = isOn;
        publishedConveyor1AutoMode = system.Conveyor1AutoMode;

        Console.WriteLine(
            $"Published conveyor-1/state -> {conveyor1Payload}");
    }

    // Публікація показань усіх сенсорів

    foreach (var sensor in sensors)
    {
        await PublishSensorReadingAsync(mqttClient, sensor);
    }

    Console.WriteLine();

    await Task.Delay(TimeSpan.FromSeconds(2));
}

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
