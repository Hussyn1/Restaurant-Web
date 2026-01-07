using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebApplication2.Services;
namespace MongoDB.Driver;



public class MenuController : Controller
{
    private readonly MongoDbService _mongoDbService;

    public MenuController(MongoDbService mongoDbService)
    {
        _mongoDbService = mongoDbService;
    }

    public async Task<IActionResult> Index()
    {
        var menuItems = await _mongoDbService.GetMenuItemsAsync();
        return View(menuItems); // Pass the menu items to the view
    }
}
