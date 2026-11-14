using System;
using System.Resources;
namespace Gobang
{
    class MainClass
    {
        static void Main(string[] args)
        {
            Console.WriteLine("hello,world!");
            string path=Path.Combine(AppContext.BaseDirectory,"..","..","..","data","Parameter.json");
            AlphaBetaAlgorithm alphaBetaAlgorithm=new AlphaBetaAlgorithm(-1,1,path,5);
            HumanMachineGame humanMachineGame= new HumanMachineGame(1,-1,alphaBetaAlgorithm.Calculate);
            humanMachineGame.Play();
            return;
        } 
    }
}