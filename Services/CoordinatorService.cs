using ISE_project.Data;
using ISE_project.Models;
using ISE_project.Services;

namespace ISE_project.Services
{
    public class CoordinatorService
    {
        private readonly IEnumerable<IBotService> _bots;
        private readonly ApplicationDbContext _context;
        private readonly List<string> _financialKeywords = new List<string>
        {
            "money", "bank", "loan", "interest", "inflation", "tax", "salary",
            "stock", "market", "crypto", "investment", "budget", "economy"
        };

        public CoordinatorService(IEnumerable<IBotService> bots, ApplicationDbContext context)
        {
            _bots = bots.ToList();
            _context = context;
        }

        private string ClassifyMessage(string userMessage)
        {
            string lowerMessage = userMessage.ToLower();
            foreach (var keyword in _financialKeywords)
            {
                if (lowerMessage.Contains(keyword))
                {
                    return "Financial";
                }
            }
            return "General";
        }

        public async Task<CoordinatorResult> ProcessAsync(string userMessage)
        {
            // Classify the message
            string category = ClassifyMessage(userMessage);

            // Select bot based on category
            IBotService selectedBot;
            if (category == "Financial")
            {
                selectedBot = _bots.FirstOrDefault(b => b.BotName.Contains("Financial"));
            }
            else
            {
                selectedBot = _bots.FirstOrDefault(b => b.BotName.Contains("General"));
            }

            // Fallback to General if not found
            if (selectedBot == null)
            {
                selectedBot = _bots.FirstOrDefault(b => b.BotName.Contains("General"));
            }

            // Simulate coordinator delay
            await Task.Delay(500);

            var reply = await selectedBot.GetReplyAsync(userMessage);

            // Log to database
            var message = new Message
            {
                UserMessage = userMessage,
                BotName = selectedBot.BotName,
                BotReply = reply,
                Category = category
            };
            _context.Messages.Add(message);
            await _context.SaveChangesAsync();

            return new CoordinatorResult
            {
                BotName = selectedBot.BotName,
                Reply = reply
            };
        }
    }
}