using Microsoft.AspNetCore.Mvc;

namespace Mission05.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Calculator()
    {
        return View();
    }
}