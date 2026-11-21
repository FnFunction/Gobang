using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tensorboard;

namespace Gobang
{
    /// <summary>
    /// alpha-beta剪枝搜索算法实现
    /// </summary>
    /// <typeparam name="Action">动作</typeparam>
    /// <typeparam name="State">状态</typeparam>
    public class AlphaBetaSearchTree<Action,State>
    {
        public delegate void GetNextState(ref State state,Action action);
        public delegate void GetLastState(ref State state,Action action);
        public delegate Action[] GetNextAction(ref State state);
        public delegate float GetValue(in State state);

        private GetNextState getNextState;
        private GetLastState getLastState;
        private GetNextAction getNextAction;
        private GetValue getValue;

        private State RootState;
        public int MaxDepth,MaxBranch;
        public Tree<(Action action,float value,bool isMaxPlayer)> searchTree;

        public AlphaBetaSearchTree(int maxDepth,int maxBranch,
            GetNextState getNextState,GetLastState getLastState,GetNextAction getNextAction,GetValue getValue
                ,State rootState,bool isRootMaxPlayer,Action rootAction){
            MaxDepth=maxDepth;
            MaxBranch=maxBranch;
            this.getNextAction=getNextAction;
            this.getNextState=getNextState;
            this.getLastState=getLastState;
            this.getValue=getValue;
            RootState=rootState;
            searchTree=new Tree<(Action action, float value, bool isMaxPlayer)>
                    ((rootAction,getValue(RootState),isRootMaxPlayer));
        }
    }
}