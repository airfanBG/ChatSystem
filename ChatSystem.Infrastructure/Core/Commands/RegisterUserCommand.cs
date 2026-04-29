using ChatSystem.Infrastructure.Core.Commands.Contracts;
using ChatSystem.Infrastructure.Core.Contracts;
using ChatSystem.Infrastructure.Core.Factories;
using ChatSystem.Infrastructure.Core.Providers.Contracts;

namespace ChatSystem.Infrastructure.Core.Commands
{
    public class RegisterUserCommand : ICommand
    {
        private readonly IChatServer chatServer;
        private readonly ICreateUserFactory createUserFactory;
        private readonly Providers.Contracts.IFormatProvider textFormatProvider;

        public RegisterUserCommand(IChatServer chatServer, ICreateUserFactory createUserFactory, Providers.Contracts.IFormatProvider textFormatProvider)
        {
            this.chatServer = chatServer;
            this.createUserFactory = createUserFactory;
            this.textFormatProvider = textFormatProvider;
        }
        public string Execute(IList<string> parameters)
        {
            string userName = parameters[0];

            //template
            if (!chatServer.CheckUser(userName))
            {
                chatServer.AddUser(createUserFactory.CreateUser(userName));
                return textFormatProvider.BuildText($"Username {userName} is registered");
            }
            else
            {
                return textFormatProvider.BuildText($"Username {userName} already exists");
            }
        }
    }
}
