using ChatSystem.Infrastructure.Core.Commands.Contracts;
using ChatSystem.Infrastructure.Core.Common;
using ChatSystem.Infrastructure.Core.Contracts;
using ChatSystem.Infrastructure.Core.Providers;
using ChatSystem.Infrastructure.Core.Providers.Contracts;

namespace ChatSystem.Infrastructure.Core.Commands
{
    public class SendRoomMessageCommand : ICommand, Providers.Contracts.IFormatProvider
    {
        private readonly IChatServer chatServer;
        private readonly Providers.Contracts.IFormatProvider textFormatProvider;
        private readonly IDatetimeProvider datetimeProvider;
        private readonly IServerState serverState;

        public SendRoomMessageCommand(IChatServer chatServer, Providers.Contracts.IFormatProvider textFormatProvider, IDatetimeProvider datetimeProvider, IServerState serverState)
        {
            this.chatServer = chatServer;
            this.textFormatProvider = textFormatProvider;
            this.datetimeProvider = datetimeProvider;
            this.serverState = serverState;
        }
        public string Execute(IList<string> parameters)
        {
            string roomName = parameters[0];
            string userName = parameters[1];
            string msg = string.Join(' ', parameters.Skip(2));

            if (!chatServer.CheckRoomExists(roomName))
            {
                return BuildText($"Chat room {roomName} doesn't exist");
            }
            else
            {
                if (chatServer.CheckRoomParticipant(roomName, userName))
                {
                    string message = BuildText("User {0} send: {1}",userName,msg);
                    chatServer.SendRoomMessage(roomName, message);
                    return (message);
                }
                else
                {

                    return BuildText("User {0} is not a member of room {1}", userName,roomName);
                }
            }
        }
        public string BuildText(string text, params string[] values)
        {
            var txt = string.Format("Date: {0,-35:D} {1}", datetimeProvider.GetCurrentDate().ToString(serverState.CultureInfo), textFormatProvider.BuildText(text, values));

            return string.Format(serverState.CultureInfo, txt, values);
        }
    }
}
