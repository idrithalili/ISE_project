using ISE_project.Services;

namespace ISE_project.Services
{
    public class BotAService : IBotService
    {
        public string BotName => "Bot A (Generalist)";

        public async Task<string> GetReplyAsync(string userMessage)
        {
            // Simulate processing delay
            await Task.Delay(1000);
            return $"General Assistant here! I received: {userMessage}";
        }
    }
}