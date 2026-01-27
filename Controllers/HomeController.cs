using ISE_project.Models;
using ISE_project.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ISE_project.Controllers
{
    public class HomeController : Controller
    {
        private readonly CoordinatorService _coordinator;
        private readonly ILogger<HomeController> _logger;

        public HomeController(CoordinatorService coordinator, ILogger<HomeController> logger)
        {
            _coordinator = coordinator;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> ProcessMessage(string userText)
        {
            var result = await _coordinator.ProcessAsync(userText);
            string selectedBot = result.BotName;
            string botReply = result.Reply;

            return Json(new
            {
                botName = selectedBot,
                message = botReply
            });
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}