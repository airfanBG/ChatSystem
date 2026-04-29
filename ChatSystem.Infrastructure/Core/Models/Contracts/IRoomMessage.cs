using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatSystem.Infrastructure.Core.Models.Contracts
{
    internal interface IRoomMessage
    {
        public int CurrentLine { get; set; }
    }
}
