using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatSystem.Infrastructure.Core.Contracts
{
    public interface IWriter
    {
        public void Write(string message);
        public void WriteLine(string message);
    }
}
