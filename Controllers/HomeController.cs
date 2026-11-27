using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Bibliotec_MVC.Models;
using Microsoft.AspNetCore.Authorization;

namespace Bibliotec_MVC.Controllers;

public class HomeController : Controller
{
    [Authorize] // Somente pessoas autenticadas/autorizadas entram
    public IActionResult Index()
    {
        return View();
    }

}
