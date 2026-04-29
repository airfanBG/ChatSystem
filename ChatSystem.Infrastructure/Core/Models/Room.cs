using ChatSystem.Infrastructure.Core.Models.Contracts;

namespace ChatSystem.Infrastructure.Core.Models
{
    public class Room : IRoom
    {
        public Room(string roomName)
        {
            Participants = new List<IUser>();
            ChatMessages = new List<string>();
            Name = roomName;
        }
        public string Name { get; set; }
        public ICollection<IUser> Participants { get; set; }
        public List<string> ChatMessages { get; set; }
    }
}
