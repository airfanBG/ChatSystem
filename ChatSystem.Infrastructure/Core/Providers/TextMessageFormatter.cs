using ChatSystem.Infrastructure.Core.Models.Contracts;
using ChatSystem.Infrastructure.Core.Providers.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatSystem.Infrastructure.Core.Providers
{
    public class TextMessageFormatter : ITextMessageProvider
    {
        private readonly IStringBuilderProvider stringBuilderProvider;

        public TextMessageFormatter(IStringBuilderProvider stringBuilderProvider)
        {
            this.stringBuilderProvider = stringBuilderProvider;
        }
        public string MessagesFormatter(IList<IMessageModel> messageModels)
        {
           foreach (var messageModel in messageModels)
            {
                stringBuilderProvider.GetBuilder().AppendLine($"Date: {messageModel.SentTime} Msg: {messageModel.Message}");
            }
            return stringBuilderProvider.ToString();
        }
    }
}
