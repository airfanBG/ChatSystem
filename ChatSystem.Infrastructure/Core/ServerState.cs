using ChatSystem.Infrastructure.Core.Contracts;
using System.Globalization;

namespace ChatSystem.Infrastructure.Core
{
    public class ServerStateEnvironment : IServerState
    {
        
        public ServerStateEnvironment(string envName, string cultureInfo)
        {
            EnvironmentName= envName;
            CultureInfo = new CultureInfo(cultureInfo);
        }
        public string EnvironmentName { get; set; }
        public CultureInfo CultureInfo { get; }

      
    }
}
