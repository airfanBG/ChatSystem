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
    public class SendMessageCommand : ICommand
    {
        private readonly IChatServer chatServer;
        private readonly ISendMessageFactory sendMessageFactory;
        private readonly IDatetimeProvider datetimeProvider;
        private readonly Providers.Contracts.IFormatProvider textFormatProvider;
        private readonly ICreateUserFactory createUserFactory;

        public SendMessageCommand(IChatServer chatServer, ISendMessageFactory sendMessageFactory, IDatetimeProvider datetimeProvider, Providers.Contracts.IFormatProvider textFormatProvider,ICreateUserFactory createUserFactory)
        {
            this.chatServer = chatServer;
            this.sendMessageFactory = sendMessageFactory;
            this.datetimeProvider = datetimeProvider;
            this.textFormatProvider = textFormatProvider;
            this.createUserFactory = createUserFactory;
        }

        public LoggerProvider LoggerProvider { get; }

        public string Execute(IList<string> parameters)
        {
            string to = parameters[0];
            string from = parameters[1];
            string msg = string.Join(' ', parameters.Skip(2));


            if (chatServer.CheckBlockeduser(to))
            {
                return textFormatProvider.BuildText($"Cannot send a message to blocked user {to}");
            }
            else
            {
                //if format is kept without user registration. it has any meaning without register.
                if (!chatServer.CheckUser(from))
                {
                    chatServer.AddUser(createUserFactory.CreateUser(from));
                }
                else if (!chatServer.CheckUser(from))
                {
                    chatServer.AddUser(createUserFactory.CreateUser(to));
                }

                var date = datetimeProvider.GetCurrentDate();
                chatServer.SendMessage(sendMessageFactory.CreateMessage(to, msg, date),from);
                return textFormatProvider.BuildText($"Message sent to {to} at: {datetimeProvider.GetCurrentDate()}");
            }

        }
    }
}
