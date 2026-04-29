namespace ChatSystem.Infrastructure.Core.Providers.Abstractions
{
    public abstract class FormatProvider : Contracts.IFormatProvider
    {
        public abstract string BuildText(string text, params string[] values);
    }
}
