using ChatSystem.Infrastructure.Core.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatSystem.Infrastructure.Core.Providers
{
    public class ConsoleWriterProvider : IWriter
    {
        public ConsoleWriterProvider(ILoggerProvider loggerProvider)
        {
            LoggerProvider = loggerProvider;
        }

        public ILoggerProvider LoggerProvider { get; }

        public void Write(string message)
        {
            LoggerProvider.Log(message);
        }

        public void WriteLine(string message)
        {
            LoggerProvider.Log(message + "\r\n");
        }
    }
}
