using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatSystem.Infrastructure.Core.Commands.Contracts
{
    public interface ICommand
    {
        //adduser pesho 123
        public string Execute(IList<string> parameters);
    }
}
