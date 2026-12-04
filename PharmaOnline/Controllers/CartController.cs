using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using PharmaOnline.Hubs;
using PharmaOnline.Models;
using PharmaOnline.Repositories;
using System.Security.Claims;

namespace PharmaOnline.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ICartRepository _cart;
        private readonly IHubContext<NotificationHub> _hubContext;

        public CartController(ICartRepository cart, IHubContext<NotificationHub> hubContext)
        {
            _cart = cart;
            _hubContext = hubContext;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> GetItems()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var items = await _cart.GetCartByUserAsync(userId);
            return Json(items);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int medicineId, int quantity = 1)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var item = new CartItem
            {
                MedicineId = medicineId,
                UserId = userId,
                Quantity = quantity,
                AddedAt = DateTime.UtcNow
            };
            await _cart.AddToCartAsync(item);
            var count = await _cart.GetCartCountAsync(userId);
            HttpContext.Session.SetInt32("CartCount", count);

            await _hubContext.Clients.All.SendAsync("ReceiveNotification", $"Medicine added to cart! Total items: {count}");

            return Json(new { success = true, cartCount = count });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int id, int quantity)
        {
            if (quantity < 1)
            {
                await _cart.RemoveFromCartAsync(id);
            }
            else
            {
                await _cart.UpdateQuantityAsync(id, quantity);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var count = await _cart.GetCartCountAsync(userId);
            HttpContext.Session.SetInt32("CartCount", count);

            await _hubContext.Clients.All.SendAsync("ReceiveNotification", $"Cart updated. Total items: {count}");

            return Json(new { success = true, cartCount = count });
        }

        [HttpPost]
        public async Task<IActionResult> Remove(int id)
        {
            await _cart.RemoveFromCartAsync(id);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var count = await _cart.GetCartCountAsync(userId);
            HttpContext.Session.SetInt32("CartCount", count);

            await _hubContext.Clients.All.SendAsync("ReceiveNotification", $"Item removed from cart. Total items: {count}");

            return Json(new { success = true, cartCount = count });
        }

        public async Task<IActionResult> GetCount()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var count = await _cart.GetCartCountAsync(userId);
            HttpContext.Session.SetInt32("CartCount", count);
            return Json(new { count });
        }
    }
}
