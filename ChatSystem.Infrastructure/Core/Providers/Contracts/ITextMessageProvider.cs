using ChatSystem.Infrastructure.Core.Models.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatSystem.Infrastructure.Core.Providers.Contracts
{
    public interface ITextMessageProvider
    {
        public string MessagesFormatter(IList<IMessageModel> messageModels);
    }
}
