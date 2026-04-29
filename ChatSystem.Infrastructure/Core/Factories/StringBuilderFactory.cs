using ChatSystem.Infrastructure.Core.Providers.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatSystem.Infrastructure.Core.Factories
{
    public class StringBuilderFactory : IStringBuilderProvider
    {
        public StringBuilder GetBuilder()
        {
           return new StringBuilder();
        }
    }
}
