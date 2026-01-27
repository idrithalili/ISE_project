namespace ISE_project.Services
{
    public interface IBotService
    {
        Task<string> GetReplyAsync(string userMessage);
        string BotName { get; }
    }
}