using ISE_project.Services;

namespace ISE_project.Services
{
    public class BotBService : IBotService
    {
        public string BotName => "Bot B (Financial)";

        public async Task<string> GetReplyAsync(string userMessage)
        {
            // Simulate processing delay
            await Task.Delay(1000);
            return $"Financial analysis complete. I processed: {userMessage}";
        }
    }
}