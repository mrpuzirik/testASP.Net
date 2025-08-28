using IS_31_Andrii_Shevchuk_Coursework1.interfaces;
using IS_31_Andrii_Shevchuk_Coursework1.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace IS_31_Andrii_Shevchuk_Coursework1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ITrain _iTrain;

        public HomeController(ILogger<HomeController> logger, ITrain iTrain)
        {
            _logger = logger;
            _iTrain = iTrain;
        }

        public IActionResult Index()
        {
            var train = _iTrain.Trains;
            return View(train);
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
