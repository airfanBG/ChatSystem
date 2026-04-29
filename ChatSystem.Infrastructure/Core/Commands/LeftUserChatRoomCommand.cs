using ChatSystem.Infrastructure.Core.Commands.Contracts;
using ChatSystem.Infrastructure.Core.Contracts;
using ChatSystem.Infrastructure.Core.Models;
using ChatSystem.Infrastructure.Core.Providers;
using ChatSystem.Infrastructure.Core.Providers.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatSystem.Infrastructure.Core.Commands
{
    public class LeftUserChatRoomCommand:ICommand
    {
        private readonly IChatServer chatServer;
        private readonly IDatetimeProvider datetimeProvider;
        private readonly Providers.Contracts.IFormatProvider textFormatProvider;

        public LeftUserChatRoomCommand(IChatServer chatServer, IDatetimeProvider datetimeProvider, Providers.Contracts.IFormatProvider textFormatProvider)
        {
            this.chatServer = chatServer;
            this.datetimeProvider = datetimeProvider;
            this.textFormatProvider = textFormatProvider;
        }
        public string Execute(IList<string> parameters)
        {
            string roomName = parameters[0];
            string userName = parameters[1];
           
            if (!chatServer.CheckRoomExists(roomName))
            {
                return textFormatProvider.BuildText($"Chat room {roomName} doesn't exist");
            }
            else
            {
                if (chatServer.CheckRoomParticipant(roomName,userName))
                {
                   chatServer.LeftUserRoom(userName, roomName);
                   return textFormatProvider.BuildText($"User {userName} left chat room {roomName} at {datetimeProvider.GetCurrentDate()}");
                }
                else
                {
                   return textFormatProvider.BuildText($"User {userName} isn't in chat room {roomName}");
                }
            }
        }
    }
}
