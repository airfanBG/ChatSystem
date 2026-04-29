using System.Globalization;

namespace ChatSystem.Infrastructure.Core.Contracts
{
    public interface IServerState
    {
        string EnvironmentName { get; set; }
        CultureInfo CultureInfo { get; }
    }
}