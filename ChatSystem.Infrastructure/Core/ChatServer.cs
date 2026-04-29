using ChatSystem.Infrastructure.Core.Contracts;
using ChatSystem.Infrastructure.Core.Models;
using ChatSystem.Infrastructure.Core.Models.Contracts;
using ChatSystem.Infrastructure.Core.Providers.Contracts;

namespace ChatSystem.Infrastructure.Core
{
    public class ChatServer : IChatServer
    {
        private readonly IDatetimeProvider datetimeProvider;
        private readonly IServerState state;
        private readonly Providers.Contracts.IFormatProvider textFormatProvider;

        private List<IUser> BlockedUsers { get; set; } = new List<IUser>();
        private IDictionary<string,IUser> Users { get; set; }
        private IDictionary<string, IRoom> ChatRooms { get; set; }

        public ChatServer()
        {
            BlockedUsers = new List<IUser>();
            ChatRooms= new Dictionary<string, IRoom>();
            Users = new Dictionary<string, IUser>();
           
        }
        public void AddUserInRoom(IUser user, string room)
        {
            ChatRooms[room].Participants.Add(user);
            user.Rooms.Add(ChatRooms[room]);
        }

        public void Block(IUser user)
        {
            var userBlock=BlockedUsers.Any(x=>x.Username== user.Username);
            if(!userBlock)
            {
                BlockedUsers.Add(user);
            }
        }

        public bool CheckRoomParticipant(string room, string user)
        {
            return ChatRooms[room].Participants.Any(x => x.Username == user);
        }

        public void CreateRoom(IRoom room)
        {
            if (!ChatRooms.ContainsKey(room.Name))
            {
                ChatRooms.Add(room.Name, room);
            }
        }

        public bool CheckRoomExists(string room)
        {
           return ChatRooms.ContainsKey(room);
        }

        public List<IMessageModel> GetUserChat(string fromUser, string toUser)
        {
            var sent = Users[fromUser].Messages.Where(x=>x.To==toUser).Select(x=>new UserMessagesModel()
            {
                SentTime=x.SentTime,
                Message=x.Message,
            }).ToList<IMessageModel>();
           

            return sent;
        }

        public void LeftUserRoom(string chatRoom, string user)
        {

            var u = ChatRooms[chatRoom].Participants.FirstOrDefault(x => x.Username == user);
            ChatRooms[chatRoom].Participants.Remove(u);

        }

        public void ReceiveMessage(IReceiveMessageModel msg, string user)
        {
            Users[user].Messages.Add(msg);

        }

        public void SendMessage(ISendMessageModel msg, string user)
        {
                Users[user].Messages.Add(msg);
           
        }

        public void SendRoomMessage(string room,string msg)
        {
            foreach (var user in ChatRooms[room].Participants)
            {
               user.Rooms.FirstOrDefault(x=>x.Name==room).ChatMessages.Add(msg);
            }
           
        }

        public bool CheckBlockeduser(string user)
        {
            return BlockedUsers.Any(x => x.Username == user);
        }

        public void AddUser(IUser user)
        {
            Users.Add(user.Username, user);
        }

        public bool CheckUser(string username)
        {
           return Users.ContainsKey(username);
        }

        public IUser GetUser(string userName)
        {
           return Users[userName];
        }
       
       
    }
}
