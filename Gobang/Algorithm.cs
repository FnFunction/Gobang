using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gobang
{
    public interface Algorithm
    {
        public void Init(int _maxplayer,int _minplayer);
        public (int,int) Calculate(in Gobang gobang);
    }
}