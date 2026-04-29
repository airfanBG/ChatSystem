using ChatSystem.Infrastructure.Core.Commands.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatSystem.Infrastructure.Core.Factories
{
    public interface ICommandFactory
    {
        public ICommand GetCommand(Type commandType);
    }
}
