using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using WebApplication2.Models;
using WebApplication2.Services;

namespace WebApplication2.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly MongoDbService _mongoDbService;

        public CartController(MongoDbService mongoDbService)
        {
            _mongoDbService = mongoDbService;
        }

        [HttpPost]
        public async Task<IActionResult> PlaceOrder(string cartData)
        {
            if (string.IsNullOrEmpty(cartData))
            {
                return RedirectToAction("Menu", "Home");
            }

            var cartItems = JsonConvert.DeserializeObject<List<CartItemViewModel>>(cartData);
            if (cartItems == null || !cartItems.Any())
            {
                return RedirectToAction("Menu", "Home");
            }

            var order = new Order
            {
                UserId = User.Identity?.Name ?? "Anonymous", // Using Name as ID for simplicity
                CustomerName = User.Identity?.Name ?? "Anonymous",
                OrderDate = DateTime.UtcNow,
                Status = "Pending",
                TotalAmount = (decimal)cartItems.Sum(i => i.Price * i.Quantity),
                Items = cartItems.Select(i => new OrderItem
                {
                    MenuId = i.Id,
                    Name = i.Name,
                    Quantity = i.Quantity,
                    Price = (decimal)i.Price
                }).ToList()
            };

            await _mongoDbService.CreateOrderAsync(order);

            return View("OrderSuccess");
        }
    }

    public class CartItemViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public double Price { get; set; }
        public int Quantity { get; set; }
    }
}
