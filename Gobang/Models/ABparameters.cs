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
using Gobang.Infrastructure.Serialization;

namespace Gobang.Models
{
    /// <summary>
    /// 值匹配模板类
    /// </summary>
    public class ValueTemplateItem
    {
        public required int[] Pattern { get; set; }
        public float Value { get; set; }
    }
    /// <summary>
    /// 棋局匹配模板类
    /// </summary>
    public class BoardTemplateItem
    {
        public required int[,] Pattern{get;set;}
        public required float[,] Value{get;set;}
    }
    /// <summary>
    /// Gobang.AI.AlphaBetaAlgorithm对应的参数
    /// </summary>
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