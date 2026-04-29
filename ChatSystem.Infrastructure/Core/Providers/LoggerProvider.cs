using ChatSystem.Infrastructure.Core.Contracts;
using ChatSystem.Infrastructure.Core.Providers.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ChatSystem.Infrastructure.Core.Providers
{
    public class LoggerProvider : ILoggerProvider
    {
        private readonly IStringBuilderProvider stringBuilderProvider;
        private string _log;

        public LoggerProvider(IServerState env, IStringBuilderProvider stringBuilderProvider)
        {
            ServerState = env;
            this.stringBuilderProvider = stringBuilderProvider;
        }
        public IServerState ServerState { get; set; }
        public void Log(string message)
        {
            if (ServerState.EnvironmentName == "Public")
            {
                Console.WriteLine(message);
            }
            else
            {
                var path = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + "\\Log.txt";
                if (File.Exists(path))
                {
                    using (StreamReader sr = File.OpenText(path))
                    {
                        string s = "";


                        while ((s = sr.ReadLine()) != null)
                        {
                            stringBuilderProvider.GetBuilder().Append(s);
                        }
                        _log = stringBuilderProvider.GetBuilder().ToString();
                    }
                }
                stringBuilderProvider.GetBuilder().AppendLine(message);
                using (var fs = File.Create(path))
                {
                    byte[] info = new UTF8Encoding(true).GetBytes(stringBuilderProvider.GetBuilder().ToString());
                    fs.Write(info, 0, info.Length);
                }
            }

        }
    }
}
