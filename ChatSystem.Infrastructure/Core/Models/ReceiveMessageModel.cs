using ChatSystem.Infrastructure.Core.Models.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatSystem.Infrastructure.Core.Models
{
    public class ReceiveMessageModel : IReceiveMessageModel
    {
        public ReceiveMessageModel(string from, string to, string msg, DateTime date)
        {
            From = from;
            To = to;
            Message = msg;
            SentTime = date;
        }
        public string To { get; set; }
        public string From { get; set; }
        public string Message { get; set; }
        public DateTime SentTime { get; set; }
    }
}
