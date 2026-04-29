namespace ChatSystem.Infrastructure.Core.Models.Contracts
{
    public interface IUser
    {
        public string Username { get; set; }
        //public List<IReceiveMessageModel> ReceivedMessages { get; set; }
        //public List<ISendMessageModel> SendMessages { get; set; }
        public List<IMessageModel> Messages { get; set; }
        public List<IRoom> Rooms { get; set; }
    }
}
