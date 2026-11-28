using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using ICSharpCode.SharpZipLib.Zip;

namespace Gobang.Core
{
    /// <summary>
    /// 棋局类
    /// 注意:默认先手为1(X),后手为-1(O)
    /// </summary>
    public class Gobang
    {
        /// <summary>
        /// 棋盘
        /// </summary>
        public int[,] board=new int[13,13];
        /// <summary>
        /// 现在玩家
        /// </summary>
        public int NowPLayer=1;
        /// <summary>
        /// 棋局是否结束
        /// </summary>
        public bool isEnd=false;
        /// <summary>
        /// 上一步位置
        /// </summary>
        public int lastPlaceI=-1,lastPlaceJ=-1;
        /// <summary>
        /// 每一步
        /// </summary>
        public List<(int i,int j)> steps=new List<(int i, int j)>();
        /// <summary>
        /// 在棋盘(i,j)位置放置棋子,并返回是否成功
        /// </summary>
        /// <param name="r">棋子的行</param>
        /// <param name="c">棋子的列</param>
        /// <returns>是否放置成功</returns>
        public bool Place(int r,int c)
        {
            if(IsEnd())return false;
            if(r<0 || r>=13 || c<0 || c>=13)    return false;
            if(board[r,c]!=0)  return false;
            board[r,c]=NowPLayer;
            NowPLayer=-NowPLayer;
            steps.Add((r,c));
            lastPlaceI=r;
            lastPlaceJ=c;
            return true;
        }
        /// <summary>
        /// 判断棋局是否结束
        /// </summary>
        /// <returns>是否结束</returns>
        public bool IsEnd()
        {
            if(lastPlaceI==-1||lastPlaceJ==-1)  return false;
            int color=board[lastPlaceI,lastPlaceJ];
            //five in row
            int min=Math.Max(lastPlaceJ-4,0);
            int max=Math.Min(lastPlaceJ+4,12);
            int sum=0;
            for(int k = min; k <= max; k++)
            {
                if(board[lastPlaceI,k]==color)
                {
                    sum++;
                    if(sum>=5)  return true;
                }
                else sum=0;
                if(sum>=5)  return true;
            }
            if(sum>=5)  return true;
            //five in col
            min=Math.Max(lastPlaceI-4,0);
            max=Math.Min(lastPlaceI+4,12);
            sum=0;
            for(int k = min; k <= max; k++)
            {
                if(board[k,lastPlaceJ]==color)
                {
                    sum++;
                    if(sum>=5)  return true;
                }
                else sum=0;
                if(sum>=5)  return true;
            }
            if(sum>=5)  return true;
            //five in d
            sum=0;
            for(int k = -4; k <= 4; k++)
            {
                if(lastPlaceI+k<0 || lastPlaceI+k>12 ||lastPlaceJ+k<0 ||lastPlaceJ+k>12)    continue;
                if(board[lastPlaceI+k,lastPlaceJ+k]==color)
                {
                    sum++;
                    if(sum>=5)  return true;
                }
                else sum=0;
            }
            if(sum>=5)  return true;
            sum=0;
            for(int k = -4; k <= 4; k++)
            {
                if(lastPlaceI+k<0 || lastPlaceI+k>12 ||lastPlaceJ-k<0 ||lastPlaceJ-k>12)    continue;
                if (board[lastPlaceI + k, lastPlaceJ - k] == color)
                {
                    sum++;
                    if(sum>=5)  return true;
                }
                else sum=0;
            }
            if(sum>=5)  return true;
            return false;
        }
        /// <summary>
        /// 输出棋盘
        /// </summary>
        public void ShowBoard()
        {
            Console.Clear();
            int rows = board.GetLength(0);
            int cols = board.GetLength(1);
            Console.WriteLine("    01020304050607080910111213");
            for (int i = 0; i < rows; i++)
            {
                Console.Write($"{(i+1) / 10}{(i+1)%10} :");
                for (int j = 0; j < cols; j++)
                {
                    switch (board[i, j])
                    {
                        case 1:
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.Write('X');
                            Console.ResetColor();
                            break;
                        case -1:
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.Write('O');
                            Console.ResetColor();
                            break;
                        default:
                            Console.Write('+');
                            break;
                    }
                    Console.Write(' ');
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }
        public bool IsEmpty(int i,int j)
        {
            return board[i,j]==0;
        }
        static public int[,] Place(int i,int j,int[,] _board,int color)
        {
            var board=(int[,])_board.Clone();
            if(color==0)    return board;
            if(!OnBoard(i,j) || board[i,j]!=0)  return board;
            else
            {
                board[i,j]=color;
                return board;
            }
        }
        /// <summary>
        /// 判断(x,y)是否在棋盘上
        /// </summary>
        /// <param name="x">行</param>
        /// <param name="y">列</param>
        /// <returns>是否在棋盘上</returns>
        static public bool OnBoard(int x,int y)
        {
            if(x<0||x>=13||y<0||y>=13)  return false;
            return true;
        }
        /// <summary>
        /// 静态的棋局终止判断函数
        /// </summary>
        /// <param name="board">棋盘</param>
        /// <param name="lastPlaceI">上一步行坐标</param>
        /// <param name="lastPlaceJ">上一步列坐标</param>
        /// <returns></returns>
        static public bool IsEnd(int[,] board,int lastPlaceI,int lastPlaceJ)
        {
            if(lastPlaceI==-1||lastPlaceJ==-1)  return false;
            int color=board[lastPlaceI,lastPlaceJ];
            //five in row
            int min=Math.Max(lastPlaceJ-4,0);
            int max=Math.Min(lastPlaceJ+4,12);
            int sum=0;
            for(int k = min; k <= max; k++)
            {
                if(board[lastPlaceI,k]==color)
                {
                    sum++;
                    if(sum>=5)  return true;
                }
                else sum=0;
                if(sum>=5)  return true;
            }
            if(sum>=5)  return true;
            //five in col
            min=Math.Max(lastPlaceI-4,0);
            max=Math.Min(lastPlaceI+4,12);
            sum=0;
            for(int k = min; k <= max; k++)
            {
                if(board[k,lastPlaceJ]==color)
                {
                    sum++;
                    if(sum>=5)  return true;
                }
                else sum=0;
                if(sum>=5)  return true;
            }
            if(sum>=5)  return true;
            //five in d
            sum=0;
            for(int k = -4; k <= 4; k++)
            {
                if(lastPlaceI+k<0 || lastPlaceI+k>12 ||lastPlaceJ+k<0 ||lastPlaceJ+k>12)    continue;
                if(board[lastPlaceI+k,lastPlaceJ+k]==color)
                {
                    sum++;
                    if(sum>=5)  return true;
                }
                else sum=0;
            }
            if(sum>=5)  return true;
            sum=0;
            for(int k = -4; k <= 4; k++)
            {
                if(lastPlaceI+k<0 || lastPlaceI+k>12 ||lastPlaceJ-k<0 ||lastPlaceJ-k>12)    continue;
                if (board[lastPlaceI + k, lastPlaceJ - k] == color)
                {
                    sum++;
                    if(sum>=5)  return true;
                }
                else sum=0;
            }
            if(sum>=5)  return true;
            return false;
        }
    }
}