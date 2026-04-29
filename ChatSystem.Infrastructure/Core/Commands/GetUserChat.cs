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
    public class GetUserChat : ICommand
    {
        private readonly IChatServer chatServer;
        private readonly ITextMessageProvider textMessageProvider;

        public GetUserChat(IChatServer chatServer, ITextMessageProvider textMessageProvider)
        {
            this.chatServer = chatServer;
            this.textMessageProvider = textMessageProvider;
        }

        public string Execute(IList<string> parameters)
        {
            string toUser = parameters[0];
            string fromUser = parameters[1];
            var data= chatServer.GetUserChat(fromUser, toUser);
            return textMessageProvider.MessagesFormatter(data);
        }
    }
}
