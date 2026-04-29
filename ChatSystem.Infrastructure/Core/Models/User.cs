using ChatSystem.Infrastructure.Core.Models.Contracts;
namespace ChatSystem.Infrastructure.Core.Models
{
    public class User : IUser
    {
        public User(string userName)
        {
            Username = userName;
            Messages = new List<IMessageModel>();
            Rooms = new List<IRoom>();
        }
        public string Username { get; set; }
        //public List<IReceiveMessageModel> ReceivedMessages { get; set; }
        //public List<ISendMessageModel> SendMessages { get; set; }
        public List<IMessageModel> Messages { get; set; }
        public List<IRoom> Rooms { get; set; }
    }
}
