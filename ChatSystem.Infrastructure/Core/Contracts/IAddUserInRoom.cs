using ChatSystem.Infrastructure.Core.Models.Contracts;

namespace ChatSystem.Infrastructure.Core.Contracts
{
    public interface IAddUserInRoom
    {
        public void AddUserInRoom(IUser user, string room);
    }
}
