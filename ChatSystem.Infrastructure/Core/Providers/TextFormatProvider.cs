using ChatSystem.Infrastructure.Core.Providers.Abstractions;

namespace ChatSystem.Infrastructure.Core.Providers
{
    public class TextFormatProvider : FormatProvider
    {
        public override string BuildText(string text, params string[] values)
        {
            return string.Format(text, values);
        }
    }
}
