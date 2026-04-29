using System.Reflection;
using Ninject.Modules;
using Ninject.Extensions.Conventions;
using ChatSystem.Infrastructure.Core.Commands.Contracts;
using Ninject;
using Ninject.Extensions.Factory;
using ChatSystem.Infrastructure.Core.Factories;
using ChatSystem.Infrastructure.Core.Contracts;
using ChatSystem.Infrastructure.Core.Providers;
using ChatSystem.Infrastructure.Core.Providers.Contracts;
using ChatSystem.Infrastructure.Core;
using ChatSystem.Infrastructure.Core.Models.Contracts;
using ChatSystem.Infrastructure.Core.Common;
using ChatSystem.Infrastructure.Core.Providers.Abstractions;

namespace ChatSystem.CLI.Module
{
    public class ChatSystemModule : NinjectModule
    {
        public override void Load()
        {
            Kernel.Bind(x =>
            {
                x.FromAssembliesInPath(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location))
                    .SelectAllClasses().Where(x=>x!=typeof(Engine) && x!=typeof(ChatServer))
                    .BindDefaultInterface();
            });
            Bind<IChatServer>().To<ChatServer>().InSingletonScope();

            Bind<IParser>().To<CommandParserProvider>();
            Bind<IServerState>().To<ServerStateEnvironment>().WithConstructorArgument("envName","Public").WithConstructorArgument("cultureInfo","en-EN");

            Bind<ITextMessageProvider>().To<TextMessageFormatter>();
            Bind<IStringBuilderProvider>().To<StringBuilderFactory>();
           
            //factories
            Bind<ICommandFactory>().ToFactory().InSingletonScope();
            Bind<ICreateRoomFactory>().ToFactory().InSingletonScope();  
            Bind<ICreateUserFactory>().ToFactory().InSingletonScope();
            Bind<ISendMessageFactory>().ToFactory().InSingletonScope();
            Bind<Infrastructure.Core.Providers.Contracts.IFormatProvider>().To<TextFormatProvider>();

            Bind(typeof(IAddUser), typeof(ICheckUser), typeof(IGetUser), typeof(IAddUserInRoom), typeof(IBlockUser), typeof(IChatRoomExists), typeof(ICheckBlockedUser), typeof(ICheckRoomParticipant), typeof(ICreateChatRoom), typeof(IGetUserChat), typeof(ILeftChatRoom), typeof(IReceiveMessage), typeof(ISendMessage), typeof(ISendRoomMessage))
               .To<IChatServer>()
               .InSingletonScope();

            Bind<ICommand>().ToMethod(context =>
            {
                Type commandType = (Type)context.Parameters.Single().GetValue(context, null);
                return (ICommand)context.Kernel.Get(commandType);
            }).NamedLikeFactoryMethod((ICommandFactory commandFactory) => commandFactory.GetCommand(null));
        }
    }
}
