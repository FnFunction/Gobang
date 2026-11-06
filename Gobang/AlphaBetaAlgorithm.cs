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
            (new int[]{1,1,1,1,1},10000F),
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

            (new int[]{0,1,1,0,1,1,0},6000F),
            (new int[]{0,1,1,0,1,1,2},5000F),
            (new int[]{0,1,1,0,1,1,-1},5000F),
            (new int[]{-1,1,1,0,1,1,0},5000F),
            (new int[]{2,1,1,0,1,1,0},5000F),
            (new int[]{-1,1,1,0,1,1,-1},5000F),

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
            (new int[]{0,1,1,1,0},1000F),
            (new int[]{0,1,1,1,-1},200F),
            (new int[]{-1,1,1,1,0},200F),
            (new int[]{2,1,1,1,0},200F),
            (new int[]{0,1,1,1,2},200F),
            //2,1
            (new int[]{0,1,0,1,0},200F),
            (new int[]{1,0,1},100F),
            (new int[]{0,1,1,0},80F),
            (new int[]{0,1,0},50F),
            (new int[]{-1,1,0},20F),
            (new int[]{0,1,-1},20F),
            /////////////////
            //5
            (new int[]{-1,-1,-1,-1,-1},-10000F),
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

            (new int[]{0,-1,-1,0,-1,-1,0},-6000F),
            (new int[]{0,-1,-1,0,-1,-1,2},-5000F),
            (new int[]{0,-1,-1,0,-1,-1,1},-5000F),
            (new int[]{1,-1,-1,0,-1,-1,0},-5000F),
            (new int[]{2,-1,-1,0,-1,-1,0},-5000F),
            (new int[]{1,-1,-1,0,-1,-1,1},-5000F),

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
            (new int[]{0,-1,-1,-1,0},-1000F),
            (new int[]{0,-1,-1,-1,1},-200F),
            (new int[]{1,-1,-1,-1,0},-200F),
            (new int[]{2,-1,-1,-1,0},-200F),
            (new int[]{0,-1,-1,-1,2},-200F),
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
        public float V(int[,] board,float v,int lastPlace_i,int lastPlace_j)
        {
            float sum_v=0F;
            List<int>[] extraction;
            GetExtraction(board,lastPlace_i,lastPlace_j,out extraction);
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
            return v+sum_v;
        }
        /// <summary>
        /// 获取board在(lastPlace_i,lastPlace_j)处横竖与对角线的提取，边界为2
        /// </summary>
        /// <param name="board">棋盘状态</param>
        /// <param name="lastPlace_i">i</param>
        /// <param name="lastPlace_j">j</param>
        /// <returns></returns>
        public void GetExtraction(in int[,] board,int lastPlace_i,int lastPlace_j,out List<int>[] extraction)
        {
            extraction=new List<int>[4];
            for(int i = 0; i < 4; i++)
            {
                extraction[i]=[2];
            }
            for(int k = -13;k < 13; k++)
            {
                if (Gobang.OnBoard(lastPlace_i + k, lastPlace_j +k))
                {
                    extraction[0].Add(board[lastPlace_i+k,lastPlace_j+k]);
                }
                if (Gobang.OnBoard(lastPlace_i, lastPlace_j + k))
                {
                    extraction[1].Add(board[lastPlace_i,lastPlace_j+k]);
                }
                if (Gobang.OnBoard(lastPlace_i+k, lastPlace_j))
                {
                    extraction[2].Add(board[lastPlace_i+k,lastPlace_j]);
                }
                if (Gobang.OnBoard(lastPlace_i-k, lastPlace_j + k))
                {
                    extraction[3].Add(board[lastPlace_i-k,lastPlace_j+k]);
                }
            }
            foreach(List<int> list in extraction)
            {
                list.Add(2);
            }
        }
        /// <summary>
        /// 计算最优解
        /// </summary>
        /// <param name="gobang">局面状态</param>
        /// <returns></returns>
        public (int,int) Calculate(in Gobang gobang)
        {
            float v_base=0.0F;
            int[,] board=new int[13,13];
            List<(int i,int j)> steps=gobang.steps;
            int color=1;
            for(int i = 0; i < steps.Count; i++)
            {
                board=Gobang.Place(steps[i].i,steps[i].j,board,color);
                v_base+=V(board,v_base,steps[i].i,steps[i].j);
            }
            List<(int LastPlaceI,int LastPlaceJ,float Weight)> nextBoard;
            GetNextBoard(gobang.board,gobang.lastPlacei,gobang.lastPlacej,out nextBoard);
            float alpha=-50000F,beta=50000F;
            int maxI=-1,maxJ=-1;
            foreach(var item in nextBoard)
            {
                board[item.LastPlaceI,item.LastPlaceJ]=maxPlayer;
                var v=Search(board,alpha,beta,false,v_base,item.LastPlaceI,item.LastPlaceJ,0);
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
        public float Search(int[,] board,float alpha,float beta,bool isMaxPlayer,float last_V,int lastPlace_i,int lastPlace_j,int depth)
        {
            if (Gobang.IsEnd(board, lastPlace_i, lastPlace_j) == true)
            {
                return isMaxPlayer?10000F:-10000F;
            }   
            float now_v=V(board,last_V,lastPlace_i,lastPlace_j);
            if(depth==max_depth)
            {
                return now_v;
            }
            List<(int PlaceI,int PlaceJ,float Weight)> nextBoardsGet;
            GetNextBoard(board,lastPlace_i,lastPlace_j,out nextBoardsGet);
            if (isMaxPlayer == true)
            {
                float vMax=-50000F;
                foreach(var item in nextBoardsGet)
                {
                    board[item.PlaceI,item.PlaceJ]=maxPlayer;
                    var v=Search(
                        board,alpha,beta,false,now_v,item.PlaceI,item.PlaceJ,depth+1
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
                float vMin=50000F;
                foreach(var item in nextBoardsGet)
                {
                    board[item.PlaceI,item.PlaceJ]=minPlayer;
                    var v=Search(
                        board,alpha,beta,true,now_v,item.PlaceI,item.PlaceJ,depth+1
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