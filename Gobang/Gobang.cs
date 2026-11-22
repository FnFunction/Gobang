using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using ICSharpCode.SharpZipLib.Zip;

namespace Gobang
{
    public static class MathPlus
    {
        static public float ManhattanDistance(float x1,float x2,float y1,float y2)
        {
            return System.MathF.Abs(x1-x2)+System.MathF.Abs(y1-y2);
        }
        /// <summary>
        /// 一个非安全的矩阵匹配函数，从values的[I,J]开始与temple匹配
        /// </summary>
        /// <typeparam name="T">anything</typeparam>
        /// <param name="temple">匹配模板</param>
        /// <param name="values">匹配对象</param>
        /// <param name="I">起始坐标I</param>
        /// <param name="J">起始坐标J</param>
        /// <param name="comparison">一个比较函数</param>
        /// <returns></returns>
        static public bool MatrixMatch<T>(in T[,] temple,in T[,] values,int I,int J,Comparison<T> comparison)
        {
            for(int i = 0; i < temple.GetLength(0); i++)
            {
                for(int j = 0; j < temple.GetLength(1); j++)
                {
                    if(comparison(values[I+i,J+j],temple[i,j])!=0)  return false;
                }
            }
            return true;
        }
        /// <summary>
        /// 一个非安全的矩阵相加函数，将sum从[I,J]开始的数组加上add
        /// </summary>
        /// <typeparam name="T">可加的类型</typeparam>
        /// <param name="sum">和</param>
        /// <param name="add">加数</param>
        /// <param name="I">起始坐标I</param>
        /// <param name="J">起始坐标J</param>
        static public void MatrixAdd<T>(ref T[,] sum,in T[,] add,int I,int J)where T : IAdditionOperators<T, T, T>
        {
            for(int i = 0; i < add.GetLength(0); i++)
            {
                for(int j = 0; j < add.GetLength(1); j++)
                {
                    sum[I+i,J+j]=sum[I+i,J+j]+add[i,j];
                }
            }
        }
        /// <summary>
        /// a从index开始的子数组是否与b相同
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        static public bool ListMatch<T>(List<T> a,List<T> b,int index)where T:IComparisonOperators<T,T,bool>
        {
            if(a.Count<b.Count+index) return false;
            for(int i = index; i < b.Count + index; i++)
            {
                if(!(a[i]==b[i-index])) return false;
            }
            return true;
        }
    }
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