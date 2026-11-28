using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using ICSharpCode.SharpZipLib.Zip;

namespace Gobang.Infrastructure
{
    public static class MathPlus
    {
        /// <summary>
        /// 两点间曼哈顿距离
        /// </summary>
        /// <param name="x1">坐标1横坐标</param>
        /// <param name="x2">坐标2横坐标</param>
        /// <param name="y1">坐标1纵坐标</param>
        /// <param name="y2">坐标2纵坐标</param>
        /// <returns></returns>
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
        /// <param name="a">被比较数列</param>
        /// <param name="b">用于比较的数列</param>
        /// <param name="index">起始索引</param>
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
}