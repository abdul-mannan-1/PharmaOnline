using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using PharmaOnline.Models;
using PharmaOnline.Repositories;
using System.Diagnostics;

namespace PharmaOnline.Controllers
{
    public class HomeController : Controller
    {
        private readonly IMedicineRepository _medicines;
        private readonly IMemoryCache _cache;

        public HomeController(IMedicineRepository medicines, IMemoryCache cache)
        {
            _medicines = medicines;
            _cache = cache;
        }

        public IActionResult Index()
        {
            ViewBag.LastSearch = HttpContext.Session.GetString("LastSearch") ?? "";
            return View();
        }

        public async Task<IActionResult> GetMedicines(string q = "")
        {
            IEnumerable<Medicine>? result;

            if (string.IsNullOrWhiteSpace(q))
            {
                if (!_cache.TryGetValue("AllMedicines", out result) || result == null)
                {
                    result = await _medicines.GetAllAsync();
                    _cache.Set("AllMedicines", result, TimeSpan.FromMinutes(5));
                }
            }
            else
            {
                HttpContext.Session.SetString("LastSearch", q);
                string cacheKey = $"Search_{q.Trim().ToLower()}";
                if (!_cache.TryGetValue(cacheKey, out result) || result == null)
                {
                    result = await _medicines.SearchAsync(q);
                    _cache.Set(cacheKey, result, TimeSpan.FromMinutes(2));
                }
            }

            return Json(result);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
