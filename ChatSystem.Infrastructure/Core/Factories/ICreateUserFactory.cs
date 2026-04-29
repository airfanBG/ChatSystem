using ChatSystem.Infrastructure.Core.Models.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatSystem.Infrastructure.Core.Factories
{
    public interface ICreateUserFactory
    {
        public IUser CreateUser(string userName);
    }
}
