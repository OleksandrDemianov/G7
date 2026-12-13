using GrainStorageScada.Web.Data;
using GrainStorageScada.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GrainStorageScada.Web.Controllers
{
    // Контролер мнемосхеми зерносховища
    // Доступ тільки для авторизованих користувачів
    [Authorize]
    public class SchemeController : Controller
    {
        // Кеш поточних показань датчиків
        private readonly LiveValuesCache _cache;

        // Контекст бази даних
        private readonly ApplicationDbContext _db;

        // Сервіс конфігурації мнемосхеми
        private readonly SchemeConfigService _scheme;

        // Кеш станів виконавчих механізмів
        private readonly ActuatorStateCache _actuatorCache;

        // Сервіс надсилання команд через MQTT
        private readonly MqttCommandService _mqttCommand;

        // Конструктор контролера
        public SchemeController(
            LiveValuesCache cache,
            ApplicationDbContext db,
            SchemeConfigService scheme,
            ActuatorStateCache actuatorCache,
            MqttCommandService mqttCommand)
        {
            _cache = cache;
            _db = db;
            _scheme = scheme;
            _actuatorCache = actuatorCache;
            _mqttCommand = mqttCommand;
        }

        // Відображення головної сторінки мнемосхеми
        public IActionResult Index()
        {
            return View();
        }

        // Отримання поточних показань датчиків
        [HttpGet]
        public IActionResult Readings()
        {
            return Json(_cache.GetAll());
        }

        // Загальне перемикання режиму керування
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "CanControl")]
        public async Task<IActionResult> AllModesCommand(string command)
        {
            if (command is not ("auto" or "manual"))
            {
                return BadRequest("Невідома команда керування.");
            }

            await _mqttCommand.SendAllModesCommandAsync(command);

            return Ok();
        }

        // Керування вентилятором аерації
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "CanControl")]
        public async Task<IActionResult> AerationCommand(string command)
        {
            // Перевірка допустимих команд
            if (command is not ("auto" or "manual" or "on" or "off"))
            {
                return BadRequest("Невідома команда керування.");
            }

            // Надсилання команди через MQTT
            await _mqttCommand.SendAerationCommandAsync(command);

            return Ok();
        }

        // Керування розвантажувальним транспортером
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "CanControl")]
        public async Task<IActionResult> UnloadingCommand(string command)
        {
            // Перевірка допустимих команд
            if (command is not ("auto" or "manual" or "on" or "off"))
            {
                return BadRequest("Невідома команда керування.");
            }

            // Надсилання команди через MQTT
            await _mqttCommand.SendUnloadingCommandAsync(command);

            return Ok();
        }

        // Керування засувкою розвантаження
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "CanControl")]
        public async Task<IActionResult> UnloadingGateCommand(string command)
        {
            // Перевірка допустимих команд
            if (command is not ("auto" or "manual" or "on" or "off"))
            {
                return BadRequest("Невідома команда керування.");
            }

            // Надсилання команди через MQTT
            await _mqttCommand.SendUnloadingGateCommandAsync(command);

            return Ok();
        }

        // Керування засувкою завантаження
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "CanControl")]
        public async Task<IActionResult> LoadingGateCommand(string command)
        {
            // Перевірка допустимих команд
            if (command is not ("auto" or "manual" or "on" or "off"))
            {
                return BadRequest("Невідома команда керування.");
            }

            // Надсилання команди через MQTT
            await _mqttCommand.SendLoadingGateCommandAsync(command);

            return Ok();
        }

        // Керування системою аспірації
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "CanControl")]
        public async Task<IActionResult> AspirationCommand(string command)
        {
            // Перевірка допустимих команд
            if (command is not ("auto" or "manual" or "on" or "off"))
            {
                return BadRequest("Невідома команда керування.");
            }

            // Надсилання команди через MQTT
            await _mqttCommand.SendAspirationCommandAsync(command);

            return Ok();
        }

        // Керування транспортером 2
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "CanControl")]
        public async Task<IActionResult> Conveyor2Command(string command)
        {
            // Перевірка допустимих команд
            if (command is not ("auto" or "manual" or "on" or "off"))
            {
                return BadRequest("Невідома команда керування.");
            }

            // Надсилання команди через MQTT
            await _mqttCommand.SendConveyor2CommandAsync(command);

            return Ok();
        }

        // Керування норією
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "CanControl")]
        public async Task<IActionResult> NoriaCommand(string command)
        {
            // Перевірка допустимих команд
            if (command is not ("auto" or "manual" or "on" or "off"))
            {
                return BadRequest("Невідома команда керування.");
            }

            // Надсилання команди через MQTT
            await _mqttCommand.SendNoriaCommandAsync(command);

            return Ok();
        }

        // Керування завантажувальним транспортером
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "CanControl")]
        public async Task<IActionResult> LoadingConveyorCommand(string command)
        {
            // Перевірка допустимих команд
            if (command is not ("auto" or "manual" or "on" or "off"))
            {
                return BadRequest("Невідома команда керування.");
            }

            // Надсилання команди через MQTT
            await _mqttCommand.SendLoadingConveyorCommandAsync(command);

            return Ok();
        }

        // Керування дозатором
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "CanControl")]
        public async Task<IActionResult> DoserCommand(string command)
        {
            if (command is not ("auto" or "manual" or "on" or "off"))
            {
                return BadRequest("Невідома команда керування.");
            }

            await _mqttCommand.SendDoserCommandAsync(command);

            return Ok();
        }

        // Керування транспортером 1
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "CanControl")]
        public async Task<IActionResult> Conveyor1Command(string command)
        {
            if (command is not ("auto" or "manual" or "on" or "off"))
            {
                return BadRequest("Невідома команда керування.");
            }

            await _mqttCommand.SendConveyor1CommandAsync(command);

            return Ok();
        }

        // Поповнення приймального бункера
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "CanControl")]
        public async Task<IActionResult> IntakeRefillCommand()
        {
            await _mqttCommand.SendIntakeRefillCommandAsync();

            return Ok();
        }

        // Очищення пилозбірника
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "CanControl")]
        public async Task<IActionResult> DustCollectorCleanCommand()
        {
            await _mqttCommand.SendDustCollectorCleanCommandAsync();

            return Ok();
        }

        // Керування пожежною сигналізацією
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "CanControl")]
        public async Task<IActionResult> FireAlarmCommand(string command)
        {
            if (command is not ("alarm" or "reset"))
            {
                return BadRequest("Невідома команда пожежної сигналізації.");
            }

            await _mqttCommand.SendFireAlarmCommandAsync(command);

            return Ok();
        }

        // Отримання поточних станів виконавчих механізмів
        [HttpPost]
        [HttpGet]
        public IActionResult Actuators()
        {
            return Json(_actuatorCache.GetAll());
        }

        // Отримання порогових значень технологічних параметрів
        [HttpGet]
        public IActionResult Thresholds()
        {
            return Json(_scheme.GetThresholds());
        }

        // Збереження поточних показань датчиків у базі даних
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "CanReadSavings")]
        public async Task<IActionResult> Save()
        {
            // Визначення поточного користувача
            string userName = User.Identity?.Name ?? "unknown";

            // Формування записів показань датчиків
            foreach (var r in _cache.GetAll())
            {
                _db.SensorSamples.Add(new SensorSample
                {
                    Topic = r.Topic,
                    Value = r.Value,
                    Unit = r.Unit,
                    MeasuredAtUtc = r.MeasuredAtUtc,
                    SavedBy = userName
                });
            }

            // Збереження записів у базі даних
            await _db.SaveChangesAsync();

            // Перехід до журналу збережених показань
            return RedirectToAction("History");
        }

        // Відображення журналу збережених показань
        public async Task<IActionResult> History()
        {
            // Отримання останніх 50 записів із бази даних
            var samples = await _db.SensorSamples
                .OrderByDescending(s => s.Id)
                .Take(50)
                .ToListAsync();

            return View(samples);
        }
    }
}