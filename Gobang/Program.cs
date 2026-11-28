using System;
using System.Resources;
using Gobang.AI;
using Gobang.Core;

namespace Gobang
{
    public class MainClass
    {
        static void Main(string[] args)
        {
            Console.WriteLine("hello,world!");
            string path=Path.Combine(AppContext.BaseDirectory,"..","..","..","data","Parameter.json");
            AlphaBetaAlgorithm alphaBetaAlgorithm=new AlphaBetaAlgorithm(-1,1,path,5,13);
            HumanMachineGame humanMachineGame= new HumanMachineGame(
                1,-1,alphaBetaAlgorithm.Calculate,alphaBetaAlgorithm.InputStep
            );
            humanMachineGame.Play();
            return;
        } 
    }
}