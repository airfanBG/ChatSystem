namespace ChatSystem.Infrastructure.Core.Contracts
{
    public interface IChatServer:IAddUser, ICheckUser,IGetUser,IAddUserInRoom,IBlockUser,ICreateChatRoom,IGetUserChat,ILeftChatRoom, IReceiveMessage, ISendMessage, ISendRoomMessage, IChatRoomExists, ICheckRoomParticipant, ICheckBlockedUser
    {
    }
}
