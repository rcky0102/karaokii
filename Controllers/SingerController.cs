using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace karaoke.Controllers;

[Authorize(Roles = "singer")]
public class SingerController : Controller
{
    public IActionResult Index()
    {
        return View("~/Views/Users/Singer/Index.cshtml");
    }
}
