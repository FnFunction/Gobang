using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Threading.Tasks;

namespace Gobang.Core
{
    public class HumanMachineGame
    {
        public delegate (int,int) Calculate();
        public delegate void InputStep((int,int) step);
        Calculate AiCalculate;
        InputStep AiInputStep;
        public Gobang gobang=new Gobang();
        public int HumanPlayer,AiPlayer;
        public HumanMachineGame(int humanPlayer,int aiPlayer,Calculate aiCalculate,InputStep inputStep)
        {
            HumanPlayer=humanPlayer;
            AiPlayer=aiPlayer;
            AiCalculate=aiCalculate;
            AiInputStep=inputStep;
        }
        public void Play()
        {
            while (!gobang.IsEnd())
            {
                gobang.ShowBoard();
                if (gobang.NowPLayer == HumanPlayer)
                {
                    int i=-1,j=-1;
                    while (gobang.Place(i-1, j-1) == false)
                    {
                        Console.WriteLine("请输入");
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
                    AiInputStep((i-1,j-1));
                }
                else
                {
                    int i,j;
                    (i,j)=AiCalculate();
                    gobang.Place(i,j);
                }
            }
            if (gobang.IsEnd() == true)
            {
                if (gobang.board[gobang.lastPlaceI, gobang.lastPlaceJ] == AiPlayer)
                {
                    gobang.ShowBoard();
                    Console.WriteLine("AI方获胜");
                }
                else
                {
                    gobang.ShowBoard();
                    Console.WriteLine("人类方获胜");
                }
            }
            Console.ReadLine();
        }
    }
}