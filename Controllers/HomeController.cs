using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApplication2.Models;
using WebApplication2.Services;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;


namespace WebApplication2.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly MongoDbService _mongoDbService;

    public HomeController(ILogger<HomeController> logger, MongoDbService mongoDbService)
    {
        _logger = logger;
        _mongoDbService = mongoDbService;
    }
    [HttpGet]
    public IActionResult Login()
    {
        _logger.LogInformation("Navigating to Login page.");
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (ModelState.IsValid)
        {
            var user = await _mongoDbService.GetUserAsync(model.Username, model.Password);
            if (user != null)
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Role, user.Role ?? "User"),
                    new Claim("UserId", user.Id.ToString())
                };

                var claimsIdentity = new ClaimsIdentity(claims, "Cookies");
                var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

                await HttpContext.SignInAsync("Cookies", claimsPrincipal);

                if (user.Role == "Admin")
                {
                    return RedirectToAction("Index", "Admin");
                }

                return RedirectToAction("Index");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            }
        }
        return View(model);
    }




    public async Task<IActionResult> Index()
    {
        _logger.LogInformation("Navigating to Index page.");
        if (!User.Identity.IsAuthenticated)
        {
            _logger.LogInformation("User not authenticated, redirecting to Login.");
            return RedirectToAction("Login");
        }

        if (User.IsInRole("Admin"))
        {
            return RedirectToAction("Index", "Admin");
        }

        return View();
    }

    public async Task<IActionResult> Menu()
    {
        if (!User.Identity.IsAuthenticated) return RedirectToAction("Login");
        if (User.IsInRole("Admin")) return RedirectToAction("Index", "Admin");
        var menuItems = await _mongoDbService.GetMenuItemsAsync();
        return View(menuItems);
    }

    public IActionResult About()
    {
        if (!User.Identity.IsAuthenticated) return RedirectToAction("Login");
        if (User.IsInRole("Admin")) return RedirectToAction("Index", "Admin");
        return View();
    }

    public IActionResult Gallery()
    {
        if (!User.Identity.IsAuthenticated) return RedirectToAction("Login");
        if (User.IsInRole("Admin")) return RedirectToAction("Index", "Admin");
        return View();
    }

    public IActionResult Chefs()
    {
        if (!User.Identity.IsAuthenticated) return RedirectToAction("Login");
        if (User.IsInRole("Admin")) return RedirectToAction("Index", "Admin");
        return View();
    }

    public IActionResult Cart()
    {
        if (!User.Identity.IsAuthenticated) return RedirectToAction("Login");
        if (User.IsInRole("Admin")) return RedirectToAction("Index", "Admin");
        return View();
    }

    public IActionResult Contact()
    {
        if (!User.Identity.IsAuthenticated) return RedirectToAction("Login");
        if (User.IsInRole("Admin")) return RedirectToAction("Index", "Admin");
        return View();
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

    //Login


    //Register
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (ModelState.IsValid)
        {
            var existingUser = await _mongoDbService.GetUserByUsernameAsync(model.Username);
            if (existingUser == null)
            {
                var newUser = new User
                {
                    Username = model.Username,
                    Password = model.Password, // You should hash the password before storing it
                    Role = "User"
                };
                await _mongoDbService.CreateUserAsync(newUser);
                return RedirectToAction("Login");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Username already exists.");
            }
        }
        return View(model);
    }
    [HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Logout()
{
    await HttpContext.SignOutAsync("Cookies");
    return RedirectToAction("Login");
}

}
