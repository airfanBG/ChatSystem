namespace ChatSystem.Infrastructure.Core.Models.Contracts
{
    public interface IReceiveMessageModel:IMessageModel
    {
        public string From { get; set; }

    }
}
