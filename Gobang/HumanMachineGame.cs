using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Threading.Tasks;

namespace Gobang
{
    abstract public class HumanMachineGame
    {
        abstract public Algorithm algorithm{get;set;}
        public Gobang gobang=new Gobang();
        public int humanPlayer,aiPlayer;
        public virtual void Init(int _humanPlayer,int _aiPlayer)
        {
            humanPlayer=_humanPlayer;
            aiPlayer=_aiPlayer;
            algorithm.Init(aiPlayer,humanPlayer);
        }
        public void Play()
        {
            while (!gobang.IsEnd())
            {
                gobang.ShowBoard();
                if (gobang.now_player == humanPlayer)
                {
                    int i=-1,j=-1;
                    while (gobang.Place(i, j) == false)
                    {
                        
                        var line=Console.ReadLine();
                        var parts=line?.Split(' ',StringSplitOptions.RemoveEmptyEntries);
                        if (parts?.Length != 2)
                        {
                            Console.WriteLine("请用“行 列”格式，例如：7 7");
                            continue;
                        }
                        if (!int.TryParse(parts[0], out i))
                        {
                            Console.WriteLine("行号不是有效整数");
                            continue;
                        }
                        if (!int.TryParse(parts[1], out j))
                        {
                            Console.WriteLine("列号不是有效整数");
                            continue;
                        }
                    } 
                }
                else
                {
                    int i,j;
                    (i,j)=algorithm.Calculate(gobang);
                    gobang.Place(i,j);
                }
            }
        }
    }
}