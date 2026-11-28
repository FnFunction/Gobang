using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using ICSharpCode.SharpZipLib.Zip;

namespace Gobang.Core
{
    public class Gobang
    {
        public int[,] board=new int[13,13];
        public int NowPLayer=1;
        public bool isEnd=false;
        public int lastPlaceI=-1,lastPlaceJ=-1;
        public List<(int i,int j)> steps=new List<(int i, int j)>();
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
        static public bool OnBoard(int x,int y)
        {
            if(x<0||x>=13||y<0||y>=13)  return false;
            return true;
        }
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