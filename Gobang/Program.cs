using System;
using System.Resources;
namespace Gobang
{
    class GameWithAlphaBetaAlgorithm : HumanMachineGame
    {
        public AlphaBetaAlgorithm alphaBetaAlgorithm;
        public override Algorithm algorithm { get ; set ;}
        public GameWithAlphaBetaAlgorithm(int maxDepth)
        {
            alphaBetaAlgorithm=new AlphaBetaAlgorithm{max_depth=maxDepth};
            algorithm=alphaBetaAlgorithm;
        }
    }
    class MainClass
    {
        static void Main(string[] args)
        {
            Console.WriteLine("hello,world!");
            GameWithAlphaBetaAlgorithm gameWithAlphaBetaAlgorithm=
                    new GameWithAlphaBetaAlgorithm(5);
            gameWithAlphaBetaAlgorithm.Init(1,-1);
            gameWithAlphaBetaAlgorithm.Play();
            return;
        } 
    }
}