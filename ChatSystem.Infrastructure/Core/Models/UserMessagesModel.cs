using ChatSystem.Infrastructure.Core.Models.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatSystem.Infrastructure.Core.Models
{
    public class UserMessagesModel:IMessageModel
    {
        public string Message { get; set; }
        public DateTime SentTime { get; set; }
        public string To { get; set; }
    }
}
