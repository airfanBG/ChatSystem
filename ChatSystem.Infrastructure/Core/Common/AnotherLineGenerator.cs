namespace ChatSystem.Infrastructure.Core.Common
{
    public class AnotherLineGenerator : ILineGenerator
    {
        private int _index = 1;
        public int GetNext
        {
            get
            {
                return _index++;
            }
        }
    }
}
