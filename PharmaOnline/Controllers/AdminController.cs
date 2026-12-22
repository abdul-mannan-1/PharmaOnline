using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using PharmaOnline.Models;
using PharmaOnline.Repositories;

namespace PharmaOnline.Controllers;

// Role-based Authorization: only users in the "Admin" role can access this portal
[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IMedicineRepository _medicines;
    private readonly IMemoryCache _cache;

    public AdminController(IMedicineRepository medicines, IMemoryCache cache)
    {
        _medicines = medicines;
        _cache = cache;
    }

    // GET: /Admin
    public async Task<IActionResult> Index()
    {
        var list = await _medicines.GetAllAsync();
        return View(list);
    }

    // Claim/Policy-based Authorization: requires "Permission" = "ManageMedicines" claim
    [Authorize(Policy = "CanManageMedicines")]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "CanManageMedicines")]
    public async Task<IActionResult> Create(Medicine medicine)
    {
        if (!ModelState.IsValid)
        {
            return View(medicine);
        }

        await _medicines.AddAsync(medicine);
        _cache.Remove("AllMedicines");
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Policy = "CanManageMedicines")]
    public async Task<IActionResult> Edit(int id)
    {
        var medicine = await _medicines.GetByIdAsync(id);
        if (medicine == null)
        {
            return NotFound();
        }
        return View(medicine);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "CanManageMedicines")]
    public async Task<IActionResult> Edit(Medicine medicine)
    {
        if (!ModelState.IsValid)
        {
            return View(medicine);
        }

        await _medicines.UpdateAsync(medicine);
        _cache.Remove("AllMedicines");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "CanManageMedicines")]
    public async Task<IActionResult> Delete(int id)
    {
        await _medicines.DeleteAsync(id);
        _cache.Remove("AllMedicines");
        return RedirectToAction(nameof(Index));
    }
}
