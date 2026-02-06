using BLL.Services;
using ISE_project.Models;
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
            /*
            //KETU DO NISI COORDINATOR LOGIC
            
            //ketu bera kot te zgjidhej random ca boti do pergjigjej, kete e fshijme
            var random = new System.Random();
            int choice = random.Next(2); 

            // ketu simulojme ate vonesen e perpunimit te mesazhit
            await Task.Delay(1000);

            string selectedBot;
            string botReply;

            if (choice == 0)
            {
                selectedBot = "Bot A (Generalist)";
                botReply = "General Assistant here! I received: " + userText;
            }
            else
            {
                selectedBot = "Bot B (Financial)";
                botReply = "Financial analysis complete. I processed: " + userText;
            }
            */

            /*
            Console.WriteLine("INPUT RECEIVED: " + userText);

            var result = await _coordinator.ProcessAsync(userText);
            string selectedBot = result.botName;
            string botReply = result.reply;

            return Json(new
            {
                botName = selectedBot,
                message = botReply
            });
            */

            var result = await _coordinator.ProcessAsync(userText);

            return Json(new
            {
                botName = result.botName,
                message = result.reply
            });

            //KETU DO MBAROJE COORDINATOR LOGIC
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