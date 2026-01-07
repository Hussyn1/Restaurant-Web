using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication2.Models;
using WebApplication2.Services;

namespace WebApplication2.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly MongoDbService _mongoDbService;

        public AdminController(MongoDbService mongoDbService)
        {
            _mongoDbService = mongoDbService;
        }

        public async Task<IActionResult> Index()
        {
            var orders = await _mongoDbService.GetAllOrdersAsync();
            var menuItems = await _mongoDbService.GetMenuItemsAsync();
            var reservations = await _mongoDbService.GetAllReservationsAsync();
            
            ViewBag.OrderCount = orders.Count;
            ViewBag.MenuCount = menuItems.Count;
            ViewBag.ReservationCount = reservations.Count;
            ViewBag.PendingOrders = orders.Count(o => o.Status == "Pending");
            
            return View();
        }

        public async Task<IActionResult> ManageReservations()
        {
            var reservations = await _mongoDbService.GetAllReservationsAsync();
            return View(reservations);
        }

        public async Task<IActionResult> ManageMenu()
        {
            var items = await _mongoDbService.GetMenuItemsAsync();
            return View(items);
        }

        public IActionResult AddMenu()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddMenu(MenuItem item)
        {
            if (ModelState.IsValid)
            {
                await _mongoDbService.CreateMenuItemAsync(item);
                return RedirectToAction("ManageMenu");
            }
            return View(item);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteMenu(string id)
        {
            await _mongoDbService.DeleteMenuItemAsync(id);
            return RedirectToAction("ManageMenu");
        }

        public async Task<IActionResult> ManageOrders()
        {
            var orders = await _mongoDbService.GetAllOrdersAsync();
            return View(orders);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateOrderStatus(string orderId, string status)
        {
            await _mongoDbService.UpdateOrderStatusAsync(orderId, status);
            return RedirectToAction("ManageOrders");
        }

        public async Task<IActionResult> EditMenu(string id)
        {
            var item = await _mongoDbService.GetMenuItemByIdAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        public async Task<IActionResult> EditMenu(MenuItem item)
        {
            if (ModelState.IsValid)
            {
                await _mongoDbService.UpdateMenuItemAsync(item);
                return RedirectToAction("ManageMenu");
            }
            return View(item);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteReservation(string id)
        {
            await _mongoDbService.DeleteReservationAsync(id);
            return RedirectToAction("ManageReservations");
        }
    }
}
