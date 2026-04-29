using ChatSystem.Infrastructure.Core.Contracts;

namespace ChatSystem.Infrastructure.Core.Providers
{
    public interface ILoggerProvider
    {
        IServerState ServerState { get; set; }

        void Log(string message);
    }
}