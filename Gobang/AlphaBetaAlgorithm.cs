using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Microsoft.VisualBasic;

namespace Gobang
{
    public class AlphaBetaAlgorithm:Algorithm
    {
        const float INF=5000000F;
        public int maxPlayer,minPlayer;
        public int max_depth;
        public int cutNum=0;
        /// <summary>
        /// 每回合搜索的状态数
        /// </summary>
        public int SearchSize=20;
        static (int[],float)[] template =
        {
            //5
            (new int[]{1,1,1,1,1},50000F),
            //4
            (new int[]{0,1,1,1,1,0},9000F),
            (new int[]{0,1,1,1,1,-1},5000F),
            (new int[]{-1,1,1,1,1,0},5000F),
            (new int[]{2,1,1,1,1,0},5000F),
            (new int[]{0,1,1,1,1,2},5000F),

            (new int[]{0,1,0,1,1,1,0},5000F),
            (new int[]{-1,1,0,1,1,1,0},5000F),
            (new int[]{2,1,0,1,1,1,0},5000F),
            (new int[]{0,1,0,1,1,1,-1},5000F),
            (new int[]{0,1,0,1,1,1,2},5000F),
            (new int[]{-1,1,0,1,1,1,-1},5000F),
            (new int[]{-1,1,1,1,0,1,-1},5000F),

            (new int[]{0,1,1,0,1,1,0},5000F),
            (new int[]{0,1,1,0,1,1,2},4000F),
            (new int[]{0,1,1,0,1,1,-1},4000F),
            (new int[]{-1,1,1,0,1,1,0},4000F),
            (new int[]{2,1,1,0,1,1,0},4000F),
            (new int[]{-1,1,1,0,1,1,-1},4000F),

            //3
            (new int[]{0,1,0,1,0,1,0},2000F),
            (new int[]{-1,1,0,1,0,1,0},1000F),
            (new int[]{0,1,0,1,0,1,-1},1000F),
            (new int[]{2,1,0,1,0,1,0},1000F),
            (new int[]{0,1,0,1,0,1,2},1000F),

            (new int[]{0,1,1,0,0,1,0},2000F),
            (new int[]{-1,1,1,0,0,1,0},1000F),
            (new int[]{0,1,1,0,0,1,-1},1000F),
            (new int[]{2,1,1,0,0,1,0},1000F),
            (new int[]{0,1,1,0,0,1,2},1000F),
            (new int[]{0,1,0,0,1,1,0},1000F),
            (new int[]{-1,1,0,0,1,1,0},1000F),
            (new int[]{2,1,0,0,1,1,0},1000F),
            (new int[]{0,1,0,0,1,1,-1},1000F),
            (new int[]{0,1,0,0,1,1,2},1000F),

            (new int[]{0,1,1,0,1,0},3000F),
            (new int[]{0,1,0,1,1,0},3000F),
            (new int[]{0,1,1,0,1,-1},2000F),
            (new int[]{-1,1,1,0,1,0},2000F),
            (new int[]{2,1,1,0,1,0},1500F),
            (new int[]{0,1,1,0,1,2},1500F),
            (new int[]{2,1,0,1,1,0},1500F),
            (new int[]{0,1,0,1,1,2},1500F),
            (new int[]{0,1,1,1,0},3000F),
            (new int[]{0,1,1,1,-1},2000F),
            (new int[]{-1,1,1,1,0},2000F),
            (new int[]{2,1,1,1,0},2000F),
            (new int[]{0,1,1,1,2},2000F),
            //2,1
            (new int[]{0,1,0,1,0},200F),
            (new int[]{1,0,1},100F),
            (new int[]{0,1,1,0},80F),
            (new int[]{0,1,0},50F),
            (new int[]{-1,1,0},20F),
            (new int[]{0,1,-1},20F),
            /////////////////
            //5
            (new int[]{-1,-1,-1,-1,-1},-50000F),
            //4
            (new int[]{0,-1,-1,-1,-1,0},-9000F),
            (new int[]{0,-1,-1,-1,-1,1},-5000F),
            (new int[]{1,-1,-1,-1,-1,0},-5000F),
            (new int[]{2,-1,-1,-1,-1,0},-5000F),
            (new int[]{0,-1,-1,-1,-1,2},-5000F),

            (new int[]{0,-1,0,-1,-1,-1,0},-5000F),
            (new int[]{1,-1,0,-1,-1,-1,0},-5000F),
            (new int[]{2,-1,0,-1,-1,-1,0},-5000F),
            (new int[]{0,-1,0,-1,-1,-1,1},-5000F),
            (new int[]{0,-1,0,-1,-1,-1,2},-5000F),
            (new int[]{1,-1,0,-1,-1,-1,1},-5000F),
            (new int[]{1,-1,-1,-1,0,-1,1},-5000F),

            (new int[]{0,-1,-1,0,-1,-1,0},-5000F),
            (new int[]{0,-1,-1,0,-1,-1,2},-4000F),
            (new int[]{0,-1,-1,0,-1,-1,1},-4000F),
            (new int[]{1,-1,-1,0,-1,-1,0},-4000F),
            (new int[]{2,-1,-1,0,-1,-1,0},-4000F),
            (new int[]{1,-1,-1,0,-1,-1,1},-4000F),

            //3
            (new int[]{0,-1,0,-1,0,-1,0},-2000F),
            (new int[]{1,-1,0,-1,0,-1,0},-1000F),
            (new int[]{0,-1,0,-1,0,-1,1},-1000F),
            (new int[]{2,-1,0,-1,0,-1,0},-1000F),
            (new int[]{0,-1,0,-1,0,-1,2},-1000F),

            (new int[]{0,-1,-1,0,0,-1,0},-2000F),
            (new int[]{1,-1,-1,0,0,-1,0},-1000F),
            (new int[]{0,-1,-1,0,0,-1,1},-1000F),
            (new int[]{2,-1,-1,0,0,-1,0},-1000F),
            (new int[]{0,-1,-1,0,0,-1,2},-1000F),
            (new int[]{0,-1,0,0,-1,-1,0},-1000F),
            (new int[]{1,-1,0,0,-1,-1,0},-1000F),
            (new int[]{2,-1,0,0,-1,-1,0},-1000F),
            (new int[]{0,-1,0,0,-1,-1,1},-1000F),
            (new int[]{0,-1,0,0,-1,-1,2},-1000F),

            (new int[]{0,-1,-1,0,-1,0},-3000F),
            (new int[]{0,-1,0,-1,-1,0},-3000F),
            (new int[]{0,-1,-1,0,-1,1},-2000F),
            (new int[]{1,-1,-1,0,-1,0},-2000F),
            (new int[]{2,-1,-1,0,-1,0},-1500F),
            (new int[]{0,-1,-1,0,-1,2},-1500F),
            (new int[]{2,-1,0,-1,-1,0},-1500F),
            (new int[]{0,-1,0,-1,-1,2},-1500F),
            (new int[]{0,-1,-1,-1,0},-3000F),
            (new int[]{0,-1,-1,-1,1},-2000F),
            (new int[]{1,-1,-1,-1,0},-2000F),
            (new int[]{2,-1,-1,-1,0},-2000F),
            (new int[]{0,-1,-1,-1,2},-2000F),
            //2,1
            (new int[]{0,-1,0,-1,0},-200F),
            (new int[]{-1,0,-1},-100F),
            (new int[]{0,-1,-1,0},-80F),
            (new int[]{0,-1,0},-50F),
            (new int[]{1,-1,0},-20F),
            (new int[]{0,-1,1},-20F),
            
        };
        public void Init(int _maxplayer,int _minplayer)
        {
            maxPlayer=_maxplayer;
            minPlayer=_minplayer;
            for(int i = 0; i < template.Length; i++)
            {
                for(int j = 0; j < template[i].Item1.Length; j++)
                {
                    if (template[i].Item1[j] == 1)
                    {
                        template[i].Item1[j]=maxPlayer;
                    }
                    else if (template[i].Item1[j] == -1)
                    {
                        template[i].Item1[j]=minPlayer;
                    }
                    
                }
            }
        }
        /// <summary>
        /// 对于maxPlayer的价值函数
        /// </summary>
        /// <param name="board">本轮棋盘状态</param>
        /// <param name="lastPlace_i">到本轮前最后一步的i</param>
        /// <param name="lastPlace_j">到本轮前最后一步的j</param>
        /// <param name="v">到本轮棋盘状态的上一个状态对max玩家计算的v</param>
        /// <returns></returns>
        public float V(in int[,] board)
        {
            float sum_v=0F;
            List<int>[] extraction;
            GetExtraction(board,out extraction);
            for(int i = 0; i < 4; i++)
            {
                var array=extraction[i];
                for(int t = 0; t < template.Length; t++)
                {
                    int[] shape;
                    float value;
                    (shape,value)=template[t];
                    for(int j = 0; j + shape.Length <= array.Count; j++)
                    {
                        if(array.Slice(j,shape.Length).SequenceEqual(shape))
                        {
                            sum_v+=value;
                        }
                    }
                }
            }
            return sum_v;
        }
        /// <summary>
        /// 获取board在(lastPlace_i,lastPlace_j)处横竖与对角线的提取，边界为2
        /// </summary>
        /// <param name="board">棋盘状态</param>
        /// <returns></returns>
        public void GetExtraction(in int[,] board,out List<int>[] extraction)
        {
            extraction=new List<int>[13*2+(13*2-1)*2];
            extraction[0]=new List<int>{2,board[0,0],board[0,1],board[0,2],board[0,3],board[0,4],board[0,5],board[0,6],board[0,7],board[0,8],board[0,9],board[0,10],board[0,11],board[0,12],2};
            extraction[1]=new List<int>{2,board[1,0],board[1,1],board[1,2],board[1,3],board[1,4],board[1,5],board[1,6],board[1,7],board[1,8],board[1,9],board[1,10],board[1,11],board[1,12],2};
            extraction[2]=new List<int>{2,board[2,0],board[2,1],board[2,2],board[2,3],board[2,4],board[2,5],board[2,6],board[2,7],board[2,8],board[2,9],board[2,10],board[2,11],board[2,12],2};
            extraction[3]=new List<int>{2,board[3,0],board[3,1],board[3,2],board[3,3],board[3,4],board[3,5],board[3,6],board[3,7],board[3,8],board[3,9],board[3,10],board[3,11],board[3,12],2};
            extraction[4]=new List<int>{2,board[4,0],board[4,1],board[4,2],board[4,3],board[4,4],board[4,5],board[4,6],board[4,7],board[4,8],board[4,9],board[4,10],board[4,11],board[4,12],2};
            extraction[5]=new List<int>{2,board[5,0],board[5,1],board[5,2],board[5,3],board[5,4],board[5,5],board[5,6],board[5,7],board[5,8],board[5,9],board[5,10],board[5,11],board[5,12],2};
            extraction[6]=new List<int>{2,board[6,0],board[6,1],board[6,2],board[6,3],board[6,4],board[6,5],board[6,6],board[6,7],board[6,8],board[6,9],board[6,10],board[6,11],board[6,12],2};
            extraction[7]=new List<int>{2,board[7,0],board[7,1],board[7,2],board[7,3],board[7,4],board[7,5],board[7,6],board[7,7],board[7,8],board[7,9],board[7,10],board[7,11],board[7,12],2};
            extraction[8]=new List<int>{2,board[8,0],board[8,1],board[8,2],board[8,3],board[8,4],board[8,5],board[8,6],board[8,7],board[8,8],board[8,9],board[8,10],board[8,11],board[8,12],2};
            extraction[9]=new List<int>{2,board[9,0],board[9,1],board[9,2],board[9,3],board[9,4],board[9,5],board[9,6],board[9,7],board[9,8],board[9,9],board[9,10],board[9,11],board[9,12],2};
            extraction[10]=new List<int>{2,board[10,0],board[10,1],board[10,2],board[10,3],board[10,4],board[10,5],board[10,6],board[10,7],board[10,8],board[10,9],board[10,10],board[10,11],board[10,12],2};
            extraction[11]=new List<int>{2,board[11,0],board[11,1],board[11,2],board[11,3],board[11,4],board[11,5],board[11,6],board[11,7],board[11,8],board[11,9],board[11,10],board[11,11],board[11,12],2};
            extraction[12]=new List<int>{2,board[12,0],board[12,1],board[12,2],board[12,3],board[12,4],board[12,5],board[12,6],board[12,7],board[12,8],board[12,9],board[12,10],board[12,11],board[12,12],2};
            extraction[13]=new List<int>{2,board[0,0],board[1,0],board[2,0],board[3,0],board[4,0],board[5,0],board[6,0],board[7,0],board[8,0],board[9,0],board[10,0],board[11,0],board[12,0],2};
            extraction[14]=new List<int>{2,board[0,1],board[1,1],board[2,1],board[3,1],board[4,1],board[5,1],board[6,1],board[7,1],board[8,1],board[9,1],board[10,1],board[11,1],board[12,1],2};
            extraction[15]=new List<int>{2,board[0,2],board[1,2],board[2,2],board[3,2],board[4,2],board[5,2],board[6,2],board[7,2],board[8,2],board[9,2],board[10,2],board[11,2],board[12,2],2};
            extraction[16]=new List<int>{2,board[0,3],board[1,3],board[2,3],board[3,3],board[4,3],board[5,3],board[6,3],board[7,3],board[8,3],board[9,3],board[10,3],board[11,3],board[12,3],2};
            extraction[17]=new List<int>{2,board[0,4],board[1,4],board[2,4],board[3,4],board[4,4],board[5,4],board[6,4],board[7,4],board[8,4],board[9,4],board[10,4],board[11,4],board[12,4],2};
            extraction[18]=new List<int>{2,board[0,5],board[1,5],board[2,5],board[3,5],board[4,5],board[5,5],board[6,5],board[7,5],board[8,5],board[9,5],board[10,5],board[11,5],board[12,5],2};
            extraction[19]=new List<int>{2,board[0,6],board[1,6],board[2,6],board[3,6],board[4,6],board[5,6],board[6,6],board[7,6],board[8,6],board[9,6],board[10,6],board[11,6],board[12,6],2};
            extraction[20]=new List<int>{2,board[0,7],board[1,7],board[2,7],board[3,7],board[4,7],board[5,7],board[6,7],board[7,7],board[8,7],board[9,7],board[10,7],board[11,7],board[12,7],2};
            extraction[21]=new List<int>{2,board[0,8],board[1,8],board[2,8],board[3,8],board[4,8],board[5,8],board[6,8],board[7,8],board[8,8],board[9,8],board[10,8],board[11,8],board[12,8],2};
            extraction[22]=new List<int>{2,board[0,9],board[1,9],board[2,9],board[3,9],board[4,9],board[5,9],board[6,9],board[7,9],board[8,9],board[9,9],board[10,9],board[11,9],board[12,9],2};
            extraction[23]=new List<int>{2,board[0,10],board[1,10],board[2,10],board[3,10],board[4,10],board[5,10],board[6,10],board[7,10],board[8,10],board[9,10],board[10,10],board[11,10],board[12,10],2};
            extraction[24]=new List<int>{2,board[0,11],board[1,11],board[2,11],board[3,11],board[4,11],board[5,11],board[6,11],board[7,11],board[8,11],board[9,11],board[10,11],board[11,11],board[12,11],2};
            extraction[25]=new List<int>{2,board[0,12],board[1,12],board[2,12],board[3,12],board[4,12],board[5,12],board[6,12],board[7,12],board[8,12],board[9,12],board[10,12],board[11,12],board[12,12],2};
            extraction[26]=new List<int>{2,board[0,0],2};
            extraction[27]=new List<int>{2,board[1,0],board[0,1],2};
            extraction[28]=new List<int>{2,board[2,0],board[1,1],board[0,2],2};
            extraction[29]=new List<int>{2,board[3,0],board[2,1],board[1,2],board[0,3],2};
            extraction[30]=new List<int>{2,board[4,0],board[3,1],board[2,2],board[1,3],board[0,4],2};
            extraction[31]=new List<int>{2,board[5,0],board[4,1],board[3,2],board[2,3],board[1,4],board[0,5],2};
            extraction[32]=new List<int>{2,board[6,0],board[5,1],board[4,2],board[3,3],board[2,4],board[1,5],board[0,6],2};
            extraction[33]=new List<int>{2,board[7,0],board[6,1],board[5,2],board[4,3],board[3,4],board[2,5],board[1,6],board[0,7],2};
            extraction[34]=new List<int>{2,board[8,0],board[7,1],board[6,2],board[5,3],board[4,4],board[3,5],board[2,6],board[1,7],board[0,8],2};
            extraction[35]=new List<int>{2,board[9,0],board[8,1],board[7,2],board[6,3],board[5,4],board[4,5],board[3,6],board[2,7],board[1,8],board[0,9],2};
            extraction[36]=new List<int>{2,board[10,0],board[9,1],board[8,2],board[7,3],board[6,4],board[5,5],board[4,6],board[3,7],board[2,8],board[1,9],board[0,10],2};
            extraction[37]=new List<int>{2,board[11,0],board[10,1],board[9,2],board[8,3],board[7,4],board[6,5],board[5,6],board[4,7],board[3,8],board[2,9],board[1,10],board[0,11],2};
            extraction[38]=new List<int>{2,board[0,0],board[1,1],board[2,2],board[3,3],board[4,4],board[5,5],board[6,6],board[7,7],board[8,8],board[9,9],board[10,10],board[11,11],board[12,12],2};
            extraction[39]=new List<int>{2,board[1,0],board[2,1],board[3,2],board[4,3],board[5,4],board[6,5],board[7,6],board[8,7],board[9,8],board[10,9],board[11,10],board[12,11],2};
            extraction[40]=new List<int>{2,board[2,0],board[3,1],board[4,2],board[5,3],board[6,4],board[7,5],board[8,6],board[9,7],board[10,8],board[11,9],board[12,10],2};
            extraction[41]=new List<int>{2,board[3,0],board[4,1],board[5,2],board[6,3],board[7,4],board[8,5],board[9,6],board[10,7],board[11,8],board[12,9],2};
            extraction[42]=new List<int>{2,board[4,0],board[5,1],board[6,2],board[7,3],board[8,4],board[9,5],board[10,6],board[11,7],board[12,8],2};
            extraction[43]=new List<int>{2,board[5,0],board[6,1],board[7,2],board[8,3],board[9,4],board[10,5],board[11,6],board[12,7],2};
            extraction[44]=new List<int>{2,board[6,0],board[7,1],board[8,2],board[9,3],board[10,4],board[11,5],board[12,6],2};
            extraction[45]=new List<int>{2,board[7,0],board[8,1],board[9,2],board[10,3],board[11,4],board[12,5],2};
            extraction[46]=new List<int>{2,board[8,0],board[9,1],board[10,2],board[11,3],board[12,4],2};
            extraction[47]=new List<int>{2,board[9,0],board[10,1],board[11,2],board[12,3],2};
            extraction[48]=new List<int>{2,board[10,0],board[11,1],board[12,2],2};
            extraction[49]=new List<int>{2,board[11,0],board[12,1],2};
            extraction[50]=new List<int>{2,board[12,0],2};
            extraction[51]=new List<int>{2,board[0,12],2};
            extraction[52]=new List<int>{2,board[1,12],board[0,11],2};
            extraction[53]=new List<int>{2,board[2,12],board[1,11],board[0,10],2};
            extraction[54]=new List<int>{2,board[3,12],board[2,11],board[1,10],board[0,9],2};
            extraction[55]=new List<int>{2,board[4,12],board[3,11],board[2,10],board[1,9],board[0,8],2};
            extraction[56]=new List<int>{2,board[5,12],board[4,11],board[3,10],board[2,9],board[1,8],board[0,7],2};
            extraction[57]=new List<int>{2,board[6,12],board[5,11],board[4,10],board[3,9],board[2,8],board[1,7],board[0,6],2};
            extraction[58]=new List<int>{2,board[7,12],board[6,11],board[5,10],board[4,9],board[3,8],board[2,7],board[1,6],board[0,5],2};
            extraction[59]=new List<int>{2,board[8,12],board[7,11],board[6,10],board[5,9],board[4,8],board[3,7],board[2,6],board[1,5],board[0,4],2};
            extraction[60]=new List<int>{2,board[9,12],board[8,11],board[7,10],board[6,9],board[5,8],board[4,7],board[3,6],board[2,5],board[1,4],board[0,3],2};
            extraction[61]=new List<int>{2,board[10,12],board[9,11],board[8,10],board[7,9],board[6,8],board[5,7],board[4,6],board[3,5],board[2,4],board[1,3],board[0,2],2};
            extraction[62]=new List<int>{2,board[11,12],board[10,11],board[9,10],board[8,9],board[7,8],board[6,7],board[5,6],board[4,5],board[3,4],board[2,3],board[1,2],board[0,1],2};
            extraction[63]=new List<int>{2,board[0,12],board[1,11],board[2,10],board[3,9],board[4,8],board[5,7],board[6,6],board[7,5],board[8,4],board[9,3],board[10,2],board[11,1],board[12,0],2};
            extraction[64]=new List<int>{2,board[1,12],board[2,11],board[3,10],board[4,9],board[5,8],board[6,7],board[7,6],board[8,5],board[9,4],board[10,3],board[11,2],board[12,1],2};
            extraction[65]=new List<int>{2,board[2,12],board[3,11],board[4,10],board[5,9],board[6,8],board[7,7],board[8,6],board[9,5],board[10,4],board[11,3],board[12,2],2};
            extraction[66]=new List<int>{2,board[3,12],board[4,11],board[5,10],board[6,9],board[7,8],board[8,7],board[9,6],board[10,5],board[11,4],board[12,3],2};
            extraction[67]=new List<int>{2,board[4,12],board[5,11],board[6,10],board[7,9],board[8,8],board[9,7],board[10,6],board[11,5],board[12,4],2};
            extraction[68]=new List<int>{2,board[5,12],board[6,11],board[7,10],board[8,9],board[9,8],board[10,7],board[11,6],board[12,5],2};
            extraction[69]=new List<int>{2,board[6,12],board[7,11],board[8,10],board[9,9],board[10,8],board[11,7],board[12,6],2};
            extraction[70]=new List<int>{2,board[7,12],board[8,11],board[9,10],board[10,9],board[11,8],board[12,7],2};
            extraction[71]=new List<int>{2,board[8,12],board[9,11],board[10,10],board[11,9],board[12,8],2};
            extraction[72]=new List<int>{2,board[9,12],board[10,11],board[11,10],board[12,9],2};
            extraction[73]=new List<int>{2,board[10,12],board[11,11],board[12,10],2};
            extraction[74]=new List<int>{2,board[11,12],board[12,11],2};
            extraction[75]=new List<int>{2,board[12,12],2};
        }
        /// <summary>
        /// 计算最优解
        /// </summary>
        /// <param name="gobang">局面状态</param>
        /// <returns></returns>
        public (int,int) Calculate(in Gobang gobang)
        {
            float v_base=V(gobang.board);
            int[,] board=(int[,])gobang.board.Clone();
            List<(int LastPlaceI,int LastPlaceJ,float Weight)> nextBoard;
            GetNextBoard(gobang.board,gobang.lastPlacei,gobang.lastPlacej,out nextBoard);
            float alpha=-INF,beta=INF;
            int maxI=-1,maxJ=-1;
            foreach(var item in nextBoard)
            {
                board[item.LastPlaceI,item.LastPlaceJ]=maxPlayer;
                var v=Search(board,alpha,beta,false,item.LastPlaceI,item.LastPlaceJ,0);
                board[item.LastPlaceI,item.LastPlaceJ]=0;
                if (v > alpha)
                {
                    maxI=item.LastPlaceI;
                    maxJ=item.LastPlaceJ;
                    alpha=v;
                }
                if(alpha>=beta) break;
            }
            Console.WriteLine("{0}/{1}",cutNum,Math.Pow(SearchSize,max_depth));
            Console.WriteLine("{0}",alpha);
            return (maxI,maxJ);
        }
        
        /// <summary>
        /// 获取本回合下一回合所有可能状态
        /// </summary>
        /// <param name="_board">本回合棋盘</param>
        /// <param name="lastPlaceI">上一步i</param>
        /// <param name="lastPlaceJ">上一步j</param>
        /// <param name="color">本步放置棋子颜色(-1或1)</param>
        /// <returns></returns>
        private void GetNextBoard(
            in int[,] board,int lastPlaceI,int lastPlaceJ,out List<(int LastPlaceI,int LastPlaceJ,float Weight)> boards
        )
        {
            boards=new List<(int LastPlaceI, int LastPlaceJ, float Weight)>();
            float gatherI=lastPlaceI,gatherJ=lastPlaceJ;
            int counter=0;
            for(int i = 0; i < 13; i++)
            {
                for(int j = 0; j < 13; j++)
                {
                    if(board[i,j]!=0)
                    {
                        gatherI+=i;
                        gatherJ+=j;
                        counter+=1;
                    }
                    else
                    {
                        boards.Add((i,j,0F));
                    }
                }
            }
            gatherI=0.8F*gatherI/(counter+1)+0.2F*lastPlaceI;
            gatherJ=0.8F*gatherJ/(counter+1)+0.2F*lastPlaceJ;
            for(int i = 0; i < boards.Count; i++)
            {
                var item=boards[i];
                item.Weight=-MathPlus.ManhattanDistance(gatherI,item.LastPlaceI,gatherJ,item.LastPlaceJ);
                boards[i]=item;
            }
            boards.Sort((x,y)=>y.Weight.CompareTo(x.Weight));
            if(boards.Count>SearchSize) boards.RemoveRange(SearchSize,boards.Count-SearchSize);
        }
        /// <summary>
        /// alpha-beta剪枝搜索算法
        /// </summary>
        /// <param name="board">本步棋盘状态</param>
        /// <param name="alpha">alpha</param>
        /// <param name="beta">beta</param>
        /// <param name="isMaxPlayer">是否为最大玩家</param>
        /// <param name="last_V">上一步的v</param>
        /// <param name="lastPlace_i">上一步位置i</param>
        /// <param name="lastPlace_j">上一步位置j</param>
        /// <param name="depth">搜索深度</param>
        /// <returns></returns>
        public float Search(int[,] board,float alpha,float beta,bool isMaxPlayer,int lastPlace_i,int lastPlace_j,int depth)
        {
            if (Gobang.IsEnd(board, lastPlace_i, lastPlace_j) == true)
            {
                return isMaxPlayer?-50000F:50000F;
            }   
            float now_v=V(board);
            if(depth==max_depth)
            {
                return now_v;
            }
            List<(int PlaceI,int PlaceJ,float Weight)> nextBoardsGet;
            GetNextBoard(board,lastPlace_i,lastPlace_j,out nextBoardsGet);
            if (isMaxPlayer == true)
            {
                float vMax=-INF;
                foreach(var item in nextBoardsGet)
                {
                    board[item.PlaceI,item.PlaceJ]=maxPlayer;
                    var v=Search(
                        board,alpha,beta,false,item.PlaceI,item.PlaceJ,depth+1
                    );
                    board[item.PlaceI,item.PlaceJ]=0;
                    vMax=MathF.Max(vMax,v);
                    alpha=MathF.Max(alpha,v);
                    if (alpha >= beta)
                    {
                        cutNum++;
                        return v;
                    }
                }
                return vMax;
            }
            else
            {
                float vMin=INF;
                foreach(var item in nextBoardsGet)
                {
                    board[item.PlaceI,item.PlaceJ]=minPlayer;
                    var v=Search(
                        board,alpha,beta,true,item.PlaceI,item.PlaceJ,depth+1
                    );
                    board[item.PlaceI,item.PlaceJ]=0;
                    beta=MathF.Min(beta,v);
                    vMin=MathF.Min(v,vMin);
                    if(alpha>=beta) {
                        cutNum++;
                        return v;
                    }
                }
                return vMin;
            }
            
        }
    }
}