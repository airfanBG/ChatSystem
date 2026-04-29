using ChatSystem.Infrastructure.Core.Commands.Contracts;
using ChatSystem.Infrastructure.Core.Contracts;
using ChatSystem.Infrastructure.Core.Factories;
using ChatSystem.Infrastructure.Core.Models;
using ChatSystem.Infrastructure.Core.Models.Contracts;
using ChatSystem.Infrastructure.Core.Providers;
using ChatSystem.Infrastructure.Core.Providers.Abstractions;
using ChatSystem.Infrastructure.Core.Providers.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatSystem.Infrastructure.Core.Commands
{
    public class BlockUserCommand : ICommand
    {
        private readonly IChatServer chatServer;
        private readonly ICreateUserFactory createUserFactory;
        private readonly IDatetimeProvider datetimeProvider;
        private readonly Providers.Contracts.IFormatProvider textFormatProvider;

        public BlockUserCommand(IChatServer chatServer, ICreateUserFactory createUserFactory, IDatetimeProvider datetimeProvider, Providers.Contracts.IFormatProvider textFormatProvider)
        {
            this.chatServer = chatServer;
            this.createUserFactory = createUserFactory;
            this.datetimeProvider = datetimeProvider;
            this.textFormatProvider = textFormatProvider;
        }

        public LoggerProvider LoggerProvider { get; }

        public string Execute(IList<string> parameters)
        {
            string user = parameters[0];
            chatServer.Block(createUserFactory.CreateUser(user));
            return textFormatProvider.BuildText($"Block user {user} from {datetimeProvider.GetCurrentDate()} to {datetimeProvider.GetCurrentDate().AddDays(1)}");
        }
    }
}
