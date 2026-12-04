using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using PharmaOnline.Models;
using PharmaOnline.Repositories;

namespace PharmaOnline.Controllers
{
    public class MedicineController : Controller
    {
        private readonly IMedicineRepository _medicines;
        private readonly IMemoryCache _cache;

        public MedicineController(IMedicineRepository medicines, IMemoryCache cache)
        {
            _medicines = medicines;
            _cache = cache;
        }

        public IActionResult Details(int id)
        {
            HttpContext.Session.SetInt32("LastViewedMedicineId", id);
            ViewBag.MedicineId = id;
            return View();
        }

        public async Task<IActionResult> GetDetails(int id)
        {
            string cacheKey = $"Medicine_{id}";
            if (!_cache.TryGetValue(cacheKey, out Medicine? medicine))
            {
                medicine = await _medicines.GetByIdAsync(id);
                if (medicine != null)
                {
                    _cache.Set(cacheKey, medicine, TimeSpan.FromMinutes(5));
                }
            }

            if (medicine == null) return NotFound();
            return Json(medicine);
        }
    }
}
