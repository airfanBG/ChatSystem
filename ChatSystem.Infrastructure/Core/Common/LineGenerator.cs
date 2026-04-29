using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatSystem.Infrastructure.Core.Common
{
    public class LineGenerator
    {
        private static LineGenerator _generator;
        private static readonly object _data = new object();

        private int _line;

        protected LineGenerator()
        {

        }
        public static LineGenerator Instance
        {
            get
            {
                lock (_data)
                {
                    if(_generator==null)
                    {
                        _generator=new LineGenerator();
                    }
                    return _generator;
                }
            }
        }
        public int GetCurrentLine
        {
            get
            {
                return ++_line;
            }
        }
    }
}
