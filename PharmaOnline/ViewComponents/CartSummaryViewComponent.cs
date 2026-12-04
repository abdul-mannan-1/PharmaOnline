using Microsoft.AspNetCore.Mvc;
using PharmaOnline.Repositories;
using System.Security.Claims;

namespace PharmaOnline.ViewComponents;

public class CartSummaryViewComponent : ViewComponent
{
    private readonly ICartRepository _cart;

    public CartSummaryViewComponent(ICartRepository cart)
    {
        _cart = cart;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        int count = 0;

        if (User.Identity != null && User.Identity.IsAuthenticated)
        {
            var sessionCount = HttpContext.Session.GetInt32("CartCount");
            if (sessionCount.HasValue)
            {
                count = sessionCount.Value;
            }
            else
            {
                var userId = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (!string.IsNullOrEmpty(userId))
                {
                    count = await _cart.GetCartCountAsync(userId);
                    HttpContext.Session.SetInt32("CartCount", count);
                }
            }
        }

        return View(count);
    }
}
