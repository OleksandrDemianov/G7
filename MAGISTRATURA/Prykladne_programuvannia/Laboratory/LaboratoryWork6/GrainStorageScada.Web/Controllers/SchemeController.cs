
using GrainStorageScada.Web.Data;
using GrainStorageScada.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GrainStorageScada.Web.Controllers
{
    [Authorize]
    public class SchemeController : Controller
    {
        private readonly LiveValuesCache _cache;
        private readonly ApplicationDbContext _db;
        private readonly SchemeConfigService _scheme;
        private readonly ActuatorStateCache _actuatorCache;

        public SchemeController(
            LiveValuesCache cache,
            ApplicationDbContext db,
            SchemeConfigService scheme,
             ActuatorStateCache actuatorCache)
        {
            _cache = cache;
            _db = db;
            _scheme = scheme;
            _actuatorCache = actuatorCache;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Readings()
        {
            return Json(_cache.GetAll());
        }

        [HttpGet]
        public IActionResult Actuators()
        {
            return Json(_actuatorCache.GetAll());
        }

        [HttpGet]
        public IActionResult Thresholds()
        {
            return Json(_scheme.GetThresholds());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "CanReadSavings")]
        public async Task<IActionResult> Save()
        {
            string userName = User.Identity?.Name ?? "unknown";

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

            await _db.SaveChangesAsync();

            return RedirectToAction("History");
        }

        public async Task<IActionResult> History()
        {
            var samples = await _db.SensorSamples
                .OrderByDescending(s => s.Id)
                .Take(50)
                .ToListAsync();

            return View(samples);
        }
    }
}

