using ChatSystem.Infrastructure.Core.Models.Contracts;

namespace ChatSystem.Infrastructure.Core.Contracts
{
    public interface IAddUser
    {
        public void AddUser(IUser user);
    }
}
