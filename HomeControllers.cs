using Microsoft.AspNetCore.Mvc;
using WebApp.Models;
namespace WebApp.Controllers;
public class HomeController : Controller
{
    CeramicContext context;
    public HomeController(CeramicContext context)
    {
        this.context = context;
    }
    public IActionResult Index()
    {
        ViewBag.Categories = context.Categories.ToList();
        return View();
    }   
}