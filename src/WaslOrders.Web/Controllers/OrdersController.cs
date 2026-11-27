using Microsoft.AspNetCore.Mvc;

namespace WaslOrders.Web.Controllers;

/// <summary>
/// MVC controller responsible solely for rendering the Wasl Orders web views.
/// </summary>
public sealed class OrdersController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View();
    }
}
