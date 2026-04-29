using ChatSystem.Infrastructure.Core.Commands.Contracts;
using ChatSystem.Infrastructure.Core.Contracts;
using ChatSystem.Infrastructure.Core.Factories;
using ChatSystem.Infrastructure.Core.Providers.Contracts;

namespace ChatSystem.Infrastructure.Core.Commands
{
    public class CreateChatRoomCommand : ICommand
    {
        private readonly IChatServer chatServer;
        private readonly ICreateRoomFactory createRoomFactory;
        private readonly IDatetimeProvider datetimeProvider;
        private readonly Providers.Contracts.IFormatProvider textFormatProvider;

        public CreateChatRoomCommand(IChatServer chatServer, ICreateRoomFactory createRoomFactory, IDatetimeProvider datetimeProvider, Providers.Contracts.IFormatProvider textFormatProvider)
        {
            this.chatServer = chatServer;
            this.createRoomFactory = createRoomFactory;
            this.datetimeProvider = datetimeProvider;
            this.textFormatProvider = textFormatProvider;
        }

        public string Execute(IList<string> parameters)
        {
            string roomName = parameters[0];
            
            if (!chatServer.CheckRoomExists(roomName))
            {
                chatServer.CreateRoom(createRoomFactory.CreateRoom(roomName));
                return textFormatProvider.BuildText($"Chat room {roomName} was created at {datetimeProvider.GetCurrentDate()}");
            }
            else
            {
               return textFormatProvider.BuildText($"Chat room {roomName} already exists");
            }
        }
    }
}
