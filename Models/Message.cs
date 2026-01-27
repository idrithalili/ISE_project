using System.ComponentModel.DataAnnotations;

namespace ISE_project.Models
{
    public class Message
    {
        [Key]
        public int Id { get; set; }
        public string UserMessage { get; set; }
        public string BotName { get; set; }
        public string BotReply { get; set; }
        public string Category { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
}