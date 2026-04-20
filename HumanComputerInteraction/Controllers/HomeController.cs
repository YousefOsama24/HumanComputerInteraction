using HumanComputerInteraction.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace HumanComputerInteraction.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index(int id=1)
        {
            
            if (id < 1) id = 1;
            if (id > 5) id = 5;

            ViewBag.Current = id;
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
    }
}
