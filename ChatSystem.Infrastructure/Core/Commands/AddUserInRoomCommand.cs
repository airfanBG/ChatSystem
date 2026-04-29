using ChatSystem.Infrastructure.Core.Commands.Contracts;
using ChatSystem.Infrastructure.Core.Contracts;
using ChatSystem.Infrastructure.Core.Factories;
using ChatSystem.Infrastructure.Core.Models;
using ChatSystem.Infrastructure.Core.Models.Contracts;
using ChatSystem.Infrastructure.Core.Providers;
using ChatSystem.Infrastructure.Core.Providers.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatSystem.Infrastructure.Core.Commands
{
    public class AddUserInRoomCommand : ICommand
    {
        private readonly IDatetimeProvider datetimeProvider;
        private readonly IChatServer chatServer;
        private readonly Providers.Contracts.IFormatProvider textFormatProvider;

        public AddUserInRoomCommand(IDatetimeProvider datetimeProvider, IChatServer chatServer, Providers.Contracts.IFormatProvider textFormatProvider)
        {
            this.datetimeProvider = datetimeProvider;
            this.chatServer = chatServer;
            this.textFormatProvider = textFormatProvider;
        }
        public string Execute(IList<string> parameters)
        {
            string roomName = parameters[0];
            string userName= parameters[1];
           
            if (!chatServer.CheckRoomExists(roomName))
            {
                return textFormatProvider.BuildText("Chat room {0} doesn't exist",roomName);
            }
            else
            {
                if (!chatServer.CheckRoomParticipant(roomName,userName))
                {
                    IUser user = chatServer.GetUser(userName);
                    chatServer.AddUserInRoom(user, roomName);
                   
                    return textFormatProvider.BuildText($"User {userName} added in chat room {roomName} {datetimeProvider.GetCurrentDate()}");
                }
                else
                {
                    return textFormatProvider.BuildText("User {0} already in chat room {1}",userName,roomName);
                }
            }
        }
    }
}
