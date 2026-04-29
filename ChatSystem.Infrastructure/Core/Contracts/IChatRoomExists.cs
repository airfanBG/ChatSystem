using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatSystem.Infrastructure.Core.Contracts
{
    public interface IChatRoomExists
    {
        public bool CheckRoomExists(string room);
    }
}
