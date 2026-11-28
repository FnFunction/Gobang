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
    /// 动作类
    /// </summary>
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
}