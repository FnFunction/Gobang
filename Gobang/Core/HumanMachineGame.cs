using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Threading.Tasks;

namespace Gobang.Core
{
    /// <summary>
    /// 人机对弈的基类
    /// 注意:机器方走子是基于其自身储存的棋局信息而非本类中的
    /// </summary>
    public class HumanMachineGame
    {
        /// <summary>
        /// (机器方)基于其储存的棋局计算其走法,并走该步
        /// </summary>
        /// <returns>返回走法的(行,列)坐标</returns>
        public delegate (int,int) Calculate();
        /// <summary>
        /// (机器方)将某一步位置加入到其储存的棋局中
        /// </summary>
        /// <param name="step">位置</param>
        public delegate void InputStep((int,int) step);
        /// <summary>
        /// 见Calculate
        /// </summary>
        private Calculate AiCalculate;
        /// <summary>
        /// 见InputStep
        /// </summary>
        private InputStep AiInputStep;
        /// <summary>
        /// 棋局
        /// </summary>
        private Gobang gobang=new Gobang();
        /// <summary>
        /// 人类,机器玩家所执棋子(1:先手,-1:后手)
        /// </summary>
        public int HumanPlayer,AiPlayer;
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="humanPlayer"></param>
        /// <param name="aiPlayer"></param>
        /// <param name="aiCalculate"></param>
        /// <param name="inputStep"></param>
        public HumanMachineGame(int humanPlayer,int aiPlayer,Calculate aiCalculate,InputStep inputStep)
        {
            HumanPlayer=humanPlayer;
            AiPlayer=aiPlayer;
            AiCalculate=aiCalculate;
            AiInputStep=inputStep;
        }
        /// <summary>
        /// 对弈函数
        /// </summary>
        public virtual void Play()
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