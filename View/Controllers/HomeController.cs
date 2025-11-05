using Microsoft.AspNetCore.Mvc;

namespace View.Controllers;

public class HomeController : Controller
{
    public HomeController()
    {
    }

    public IActionResult Index()
    {
        return RedirectToAction("Index", "Courses");
    }
}
