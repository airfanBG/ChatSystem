namespace ChatSystem.Infrastructure.Core.Models.Contracts
{
    public interface ISendMessageModel:IMessageModel
    {
        public string To { get; set; }
    }
}
