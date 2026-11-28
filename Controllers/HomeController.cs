using Microsoft.AspNetCore.Mvc;

namespace StudentPortal.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
}
