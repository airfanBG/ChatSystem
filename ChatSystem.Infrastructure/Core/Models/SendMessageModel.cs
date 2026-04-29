using ChatSystem.Infrastructure.Core.Models.Contracts;

namespace ChatSystem.Infrastructure.Core.Models
{
    public class SendMessageModel : ISendMessageModel
    {
        public SendMessageModel(string to, string msg, DateTime date)
        {
            To = to;
            Message = msg;
            SentTime = date;
            
        }
        public string To { get; set; }
        public string Message { get; set; }
        public DateTime SentTime { get; set; }
    }
}
