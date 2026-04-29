namespace ChatSystem.Infrastructure.Core.Models.Contracts
{
    public interface IMessageModel
    {
        public string To { get; set; }
        public string Message { get; set; }
        public DateTime SentTime { get; set; }
    }
}
