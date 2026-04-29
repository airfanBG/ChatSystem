namespace ChatSystem.Infrastructure.Core.Providers.Contracts
{
    public interface IFormatProvider
    {
        public string BuildText(string text, params string[] values);
    }
}
