using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Microsoft.VisualBasic;
using System.IO;
using System.Text.Json;
using System.Numerics;
using System.Data;
using System.Text.Json.Serialization;
using Google.Protobuf.WellKnownTypes;


namespace Gobang
{
    
    public class AlphaBetaAlgorithm
    {
        const float INF = 5000000F;
        public int MaxPlayer,MinPlayer;
        public float ChooseRate=0.9F;
        public int MaxDepth;
        public int CutNum=0;
        public int NodeNum=0;
        /// <summary>
        /// 每回合搜索的状态数
        /// </summary>
        public int SearchSize=14;
        /// <summary>
        /// 参数
        /// </summary>
        public ABparameters Parameters;
        public AlphaBetaSearchTree<GobangState,GobangAction> alphaBetaSearchTree;
        public AlphaBetaAlgorithm(int maxPlayer,int minPlayer,string path,int depth)
        {
            MaxPlayer=maxPlayer;
            MinPlayer=minPlayer;
            Parameters=new ABparameters(path);
            Parameters.Init(MaxPlayer,MinPlayer);
            MaxDepth=depth;
            alphaBetaSearchTree=new AlphaBetaSearchTree<GobangState, GobangAction>(
                MaxDepth,GobangState.GetNextBoard,GobangState.GetLastBoard,
                GetNextActions,V, IsEnd, new GobangState(),MaxPlayer==1
                ,new GobangAction(),INF:INF
            );
        }
        public void Init(int maxPlayer,int minPlayer,string path)
        {
            MaxPlayer=maxPlayer;
            MinPlayer=minPlayer;
            Parameters=new ABparameters(path);
            Parameters.Init(MaxPlayer,MinPlayer);
        }
        /// <summary>
        /// 对于maxPlayer的价值函数
        /// </summary>
        /// <param name="board">本轮棋盘状态</param>
        /// <returns>对max玩家的V值</returns>
        public float V(in GobangState gobangState)
        {
            float sum_v=0F;
            List<int>[] extraction;
            GetExtraction(gobangState,out extraction);
            for(int i = 0; i < extraction.Length; i++)
            {
                var array=extraction[i];
                for(int t = 0; t < Parameters.ValueTemplate.Count; t++)
                {
                    var item=Parameters.ValueTemplate[t];
                    for(int j = 0; j + item.Pattern.Length <= array.Count; j++)
                    {
                        if(array.Slice(j,item.Pattern.Length).SequenceEqual(item.Pattern))
                        {
                            sum_v+=item.Value;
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
        /// <param name="extraction">输出变量，所有行列对角线的提取</param>
        private static void GetExtraction(in GobangState board,out List<int>[] extraction)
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
        public static bool IsEnd(in GobangState gobangState)
        {
            return Gobang.IsEnd(gobangState.board,gobangState.lastPlaceI,gobangState.lastPlaceJ);
        }
        /// <summary>
        /// 计算最优解
        /// </summary>
        /// <param name="gobang">局面状态</param>
        /// <returns></returns>
        public (int,int) Calculate()
        {
            var action=alphaBetaSearchTree.GetAction();
            alphaBetaSearchTree.Select(action);
            return (action.I,action.J);
        }
        public void InputStep((int I,int J) step)
        {
            alphaBetaSearchTree.Select(new GobangAction(step));
        }
        
        /// <summary>
        /// 获取本回合下一回合所有可能状态
        /// </summary>
        /// <param name="board">本回合棋盘</param>
        /// <param name="lastPlaceI">上一步i</param>
        /// <param name="lastPlaceJ">上一步j</param>
        /// <param name="boards">输出变量:下一步(经过剪切)</param>
        /// <returns></returns>
        public GobangAction[] GetNextActions(in GobangState state)
        {
            var board = state.board;

            // 合并 Max/Min 分支：只有一个模板集合不同
            var templates = state.color == MaxPlayer
                ? Parameters.MaxPlayerBoardTemplate
                : Parameters.MinPlayerBoardTemplate;

            // 1) 用栈上 Span，避免 float[,] 堆分配与二维索引
            Span<float> valueBoard = stackalloc float[169];
            valueBoard.Clear();

            const int ANY = -10;

            // 2) 内联 MatrixMatch + MatrixAdd，消除委托调用
            foreach (var item in templates)
            {
                var pattern = item.Pattern;
                var values  = item.Value;
                int pi = pattern.GetLength(0);
                int pj = pattern.GetLength(1);
                int iMax = 13 - pi;
                int jMax = 13 - pj;

                for (int I = 0; I <= iMax; I++)
                {
                    for (int J = 0; J <= jMax; J++)
                    {
                        bool matched = true;
                        for (int i = 0; i < pi; i++)
                        {
                            int boardRow = I + i;
                            for (int j = 0; j < pj; j++)
                            {
                                int pv = pattern[i, j];
                                // 与原 Compare 等价，但去掉委托
                                if (pv != ANY && board[boardRow, J + j] != pv)
                                {
                                    matched = false;
                                    break;
                                }
                            }
                            if (!matched) break;
                        }
                        if (!matched) continue;

                        for (int i = 0; i < pi; i++)
                        {
                            int idx = (I + i) * 13 + J;
                            for (int j = 0; j < pj; j++)
                                valueBoard[idx + j] += values[i, j];
                        }
                    }
                }
            }

            // 3) 收集候选（预分配容量），用 int 距离代替 float 曼哈顿距离
            int lastI = state.lastPlaceI;
            int lastJ = state.lastPlaceJ;
            float chooseRate = ChooseRate;
            float otherRate  = 1f - chooseRate;

            int total = 0;
            for (int i = 0; i < 13; i++)
                for (int j = 0; j < 13; j++)
                    if (board[i, j] == 0) total++;

            var candidates = new (int I, int J, float W)[total];
            int c = 0;
            for (int i = 0; i < 13; i++)
            {
                for (int j = 0; j < 13; j++)
                {
                    if (board[i, j] != 0) continue;
                    int dist = Math.Abs(i - lastI) + Math.Abs(j - lastJ);
                    candidates[c++] = (i, j, valueBoard[i * 13 + j] * chooseRate - otherRate * dist);
                }
            }

            // 4) 排序后截取 top-N
            Array.Sort(candidates, static (a, b) => b.W.CompareTo(a.W));
            int n = Math.Min(total, SearchSize);
            var actions = new GobangAction[n];
            for (int i = 0; i < n; i++)
                actions[i] = new GobangAction((candidates[i].I, candidates[i].J));
            return actions;
        }
    }
    public class ValueTemplateItem
    {
        public required int[] Pattern { get; set; }
        public float Value { get; set; }
    }
    public class BoardTemplateItem
    {
        public required int[,] Pattern{get;set;}
        public required float[,] Value{get;set;}
    }
    public class GobangState
    {
        public int[,] board=new int[13,13];
        public int lastPlaceI,lastPlaceJ;
        public List<(int I,int J)> steps;
        public int color=1;
        public GobangState(){
            lastPlaceI=-1;
            lastPlaceJ=-1;
            steps=new List<(int I, int J)>();
        }
        public GobangState(Gobang gobang)
        {
            board=(int[,])gobang.board.Clone();
            color=gobang.NowPLayer;
            lastPlaceI=gobang.lastPlaceI;
            lastPlaceJ=gobang.lastPlaceJ;
            steps=new List<(int I, int J)>();
        }
        public int this[int i,int j]
        {
            get
            {
                return board[i,j];
            }
            set
            {
                board[i,j]=value;
            }
        }
        public static void GetNextBoard(ref GobangState state,GobangAction action)
        {
            state[action.I,action.J]=state.color;
            state.steps.Add((action.I,action.J));
            (state.lastPlaceI,state.lastPlaceJ)=state.steps[state.steps.Count-1];
            state.color=-state.color;
        }
        public static void GetLastBoard(ref GobangState state,GobangAction action)
        {
            if(state.steps.Count==0)    throw new Exception($"Try to find the last step of the first step!State{state.ToString}");
            state[action.I,action.J]=0;
            state.steps.RemoveAt(state.steps.Count-1);
            (state.lastPlaceI,state.lastPlaceJ)=state.steps[state.steps.Count-1];
            state.color=-state.color;
        }
        public override string ToString()
        {
            string s=$"lastPlaceI:{lastPlaceI}\nlastPlaceJ:{lastPlaceJ}\n";
            s+=$"steps:\n";
            foreach(var item in steps)
            {
                s=s+item.ToString()+" ";
            }
            s+="\nboard:\n";
            for(int i = 0; i < 13; i++)
            {
                for(int j = 0; j < 13; j++)
                {
                    s+=$"{board[i,j]} ";
                }
                s+="\n";
            }
            return s;


        }
    }
    public class GobangAction
        :IEqualityOperators<GobangAction, GobangAction, bool>, IEquatable<GobangAction>
    {
        public int I;
        public int J;
        public GobangAction()
        {
            I=-1;
            J=-1;
        }
        public GobangAction(Tuple<int,int> tuple)
        {
            I=tuple.Item1;
            J=tuple.Item2;
        }
        public GobangAction((int,int) tuple)
        {
            I=tuple.Item1;
            J=tuple.Item2;
        }
        public static bool operator ==(GobangAction? action1,GobangAction? action2)
        {
            
            if(action1 is null && action2 is null)  return true;
            if(action1 is not null && action2 is null)  return false;
            if(action1 is null && action2 is not null)  return false;
            return (action1!.I==action2!.I)&&(action1!.J==action2!.J);
        }
        public static bool operator !=(GobangAction? action1,GobangAction? action2)
        {
            if(action1 is null && action2 is null)  return false;
            if(action1 is not null && action2 is null)  return true;
            if(action1 is null && action2 is not null)  return true;
            return (action1!.I!=action2!.I)||(action1!.J!=action2!.J);
        }
        public bool Equals(GobangAction? gobangAction)
        {
            return this==gobangAction;
        }
        public override bool Equals(object? obj)
        {
            if(obj is GobangAction action)
            {
                return this==action;
            }
            if(obj is Tuple<int,int> tuple)
            {
                return this==new GobangAction(tuple);
            }
            if(obj is ValueTuple<int, int> vTuple)
            {
                return this==new GobangAction(vTuple);
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(I, J);
        }
    }
    public class ABparameters
    {
        public List<ValueTemplateItem> ValueTemplate{get;set;}
        public List<BoardTemplateItem> MaxPlayerBoardTemplate{get;set;}
        public List<BoardTemplateItem> MinPlayerBoardTemplate{get;set;}
        const int ANY=-10;
        public Comparison<int> comparison=Compare;
        private static readonly JsonSerializerOptions Options = new()
        {
            IncludeFields = true,
            Converters = { new Int2DArrayConverter() ,
                            new Float2DArrayConverter()} // 注册自定义转换器
        };
        static public int Compare(int x,int y)
        {
            if(x==ANY||y==ANY)  return 0;
            return x==y?0:(x<y?-1:1);
        }
        public ABparameters()
        {
            ValueTemplate=new List<ValueTemplateItem>();
            MaxPlayerBoardTemplate=new List<BoardTemplateItem>();
            MinPlayerBoardTemplate=new List<BoardTemplateItem>();
        }
        public ABparameters(string path)
        {
            ValueTemplate=new List<ValueTemplateItem>();
            MaxPlayerBoardTemplate=new List<BoardTemplateItem>();
            MinPlayerBoardTemplate=new List<BoardTemplateItem>();
            ImportData(path);
        }
        public void ImportData(string path)
        {
            string json=File.ReadAllText(path);
            ABparameters? aBparameters=JsonSerializer.Deserialize<ABparameters>(json,Options);
            if(aBparameters==null) Console.WriteLine("读取文件错误");
            else
            {
                ValueTemplate=aBparameters.ValueTemplate;
                MaxPlayerBoardTemplate=aBparameters.MaxPlayerBoardTemplate;
                MinPlayerBoardTemplate=aBparameters.MinPlayerBoardTemplate;
            }
        }
        public void SaveData(string path)
        {
            string json=JsonSerializer.Serialize(this,Options);
            File.WriteAllText(path,json);
        }
        public void Init(int maxPlayer,int minPlayer)
        {
            for(int i = 0; i < ValueTemplate.Count; i++)
            {
                for(int j = 0; j < ValueTemplate[i].Pattern.Length; j++)
                {
                    if(ValueTemplate[i].Pattern[j]==1)  ValueTemplate[i].Pattern[j]=maxPlayer;
                    else if(ValueTemplate[i].Pattern[j]==-1)  ValueTemplate[i].Pattern[j]=minPlayer;
                }
            }
            for(int t=0;t < MaxPlayerBoardTemplate.Count; t++)
            {
                for(int i = 0; i < MaxPlayerBoardTemplate[t].Pattern.GetLength(0); i++)
                {
                    for(int j = 0; j < MaxPlayerBoardTemplate[t].Pattern.GetLength(1); j++)
                    {
                        if(MaxPlayerBoardTemplate[t].Pattern[i,j]==1)   MaxPlayerBoardTemplate[t].Pattern[i,j]=maxPlayer;
                        else if(MaxPlayerBoardTemplate[t].Pattern[i,j]==-1)  MaxPlayerBoardTemplate[t].Pattern[i,j]=minPlayer;
                    }
                }
            }
            for(int t=0;t < MinPlayerBoardTemplate.Count; t++)
            {
                for(int i = 0; i < MinPlayerBoardTemplate[t].Pattern.GetLength(0); i++)
                {
                    for(int j = 0; j < MinPlayerBoardTemplate[t].Pattern.GetLength(1); j++)
                    {
                        if(MinPlayerBoardTemplate[t].Pattern[i,j]==1)   MinPlayerBoardTemplate[t].Pattern[i,j]=maxPlayer;
                        else if(MinPlayerBoardTemplate[t].Pattern[i,j]==-1)  MinPlayerBoardTemplate[t].Pattern[i,j]=minPlayer;
                    }
                }
            }
        }
    }
}