using ChatSystem.Infrastructure.Core.Models.Contracts;

namespace ChatSystem.Infrastructure.Core.Factories
{
    public interface ICreateRoomFactory
    {
        public IRoom CreateRoom(string roomName);
    }
  
}
