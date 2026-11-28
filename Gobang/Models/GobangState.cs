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

namespace Gobang.Models
{
    /// <summary>
    /// 状态类
    /// </summary>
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
        public GobangState(Core.Gobang gobang)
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
}