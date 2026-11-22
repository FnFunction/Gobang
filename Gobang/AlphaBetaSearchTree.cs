using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Tensorboard;

namespace Gobang
{
    /// <summary>
    /// alpha-beta剪枝搜索算法实现
    /// </summary>
    /// <typeparam name="Action">动作</typeparam>
    /// <typeparam name="State">状态</typeparam>
    public class AlphaBetaSearchTree<State,Action>
            where Action:IEqualityOperators<Action,Action,bool>
    {
        public delegate void GetNextState(ref State state,Action action);
        public delegate void GetLastState(ref State state,Action action);
        public delegate Action[] GetNextAction(in State state);
        public delegate float GetValue(in State state);
        public delegate bool IsEnd(in State state);

        private GetNextState getNextState;
        private GetLastState getLastState;
        private GetNextAction getNextAction;
        private GetValue getValue;
        private IsEnd isEnd;

        private State RootState;
        private float INF=5000000;
        public int MaxDepth;
        /// <summary>
        /// action:到达本步上一个动作
        /// value:本步值
        /// isMaxPlayer:本步是否为最大化玩家
        /// </summary>
        public Tree<(Action action,float value,bool isMaxPlayer)> searchTree;
        /// <summary>
        /// 初始化函数
        /// </summary>
        /// <param name="maxDepth">最大搜索深度</param>
        /// <param name="rootState">根节点(本步)状态</param>
        /// <param name="isRootMaxPlayer">根节点是否为最大化玩家</param>
        /// <param name="rootAction">根节点上一步采取的动作</param>
        /// <param name="INF">正无穷</param>
        public AlphaBetaSearchTree(int maxDepth,
            GetNextState getNextState,GetLastState getLastState,GetNextAction getNextAction,GetValue getValue
                ,IsEnd isEnd,State rootState,bool isRootMaxPlayer,Action rootAction,float INF=5000000){
            MaxDepth=maxDepth;
            this.getNextAction=getNextAction;
            this.getNextState=getNextState;
            this.getLastState=getLastState;
            this.getValue=getValue;
            this.isEnd=isEnd;
            RootState=rootState;
            searchTree=new Tree<(Action action, float value, bool isMaxPlayer)>
                    ((rootAction,getValue(RootState),isRootMaxPlayer));
            this.INF=INF;
        }
        /// <summary>
        /// 在根节点下选择动作
        /// </summary>
        /// <param name="action">动作</param>
        public void Select(Action action)
        {
            var nextAction=searchTree.GetChildPath(new TreePath());
            foreach(var item in nextAction)
            {
                if(action == searchTree[item].action)
                {
                    getNextState(ref RootState,action);
                    searchTree=searchTree.GetChildTree(item);
                    return;
                }
            }
            getNextState(ref RootState,action);
            (Action action, float value, bool isMaxPlayer) treeRoot=searchTree[new TreePath()];
            treeRoot.action=action;
            treeRoot.isMaxPlayer=!treeRoot.isMaxPlayer;
            treeRoot.value=0F;
            searchTree=new Tree<(Action action, float value, bool isMaxPlayer)>(treeRoot);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="path">本步搜索树路径</param>
        /// <param name="state">本步状态</param>
        /// <param name="alpha">Alpha</param>
        /// <param name="beta">Beta</param>
        /// <returns>本步值</returns>
        private float Search(TreePath path,ref State state,float alpha,float beta)
        {
            if(path.Count==MaxDepth || isEnd(state) == true)
            {
                searchTree[path]=(
                    searchTree[path].action,getValue(state),searchTree[path].isMaxPlayer
                );
                return searchTree[path].value;
            }
            (Action action, float value, bool isMaxPlayer) nowNode=searchTree[path];
            if (nowNode.isMaxPlayer == true)
            {
                if (!searchTree.IsLeaf(path))
                {
                    float v=-INF;
                    var nextAction=searchTree.GetChildNode(path);
                    for(int i = 0; i < nextAction.Count; i++)
                    {
                        var item=nextAction[i];
                        getNextState(ref state,item.value.action);
                        float _v=Search(item.treePath,ref state,alpha,beta);
                        getLastState(ref state,item.value.action);
                        v=MathF.Max(v,_v);
                        alpha=MathF.Max(v,alpha);
                        if (alpha >= beta)
                        {
                            searchTree[path]=(searchTree[path].action,alpha,true);
                            return alpha;
                        }
                    }
                    searchTree[path]=(searchTree[path].action,alpha,true);
                    return alpha;
                }
                else
                {
                    float v=-INF;
                    var nextAction=getNextAction(state);
                    
                    for(int i = 0; i < nextAction.Length; i++)
                    {
                        var action=nextAction[i];
                        (Action action, float value, bool isMaxPlayer) item=
                            (action,0.0F,false);
                        var _path=searchTree.AddChild(path,item);
                        getNextState(ref state,action);
                        float _v=Search(_path,ref state,alpha,beta);
                        getLastState(ref state,action);
                        v=MathF.Max(v,_v);
                        alpha=MathF.Max(v,alpha);
                        if (alpha >= beta)
                        {
                            searchTree[path]=(searchTree[path].action,alpha,true);
                            return alpha;
                        }
                    }

                    searchTree[path]=(searchTree[path].action,alpha,true);
                    return alpha;
                }
            }
            else
            {
                if (!searchTree.IsLeaf(path))
                {
                    float v=INF;
                    var nextAction=searchTree.GetChildNode(path);
                    for(int i = 0; i < nextAction.Count; i++)
                    {
                        var item=nextAction[i];
                        getNextState(ref state,item.value.action);
                        float _v=Search(item.treePath,ref state,alpha,beta);
                        getLastState(ref state,item.value.action);
                        v=MathF.Min(v,_v);
                        beta=MathF.Min(v,beta);
                        if (alpha >= beta)
                        {
                            searchTree[path]=(searchTree[path].action,beta,false);
                            return beta;
                        }
                    }
                    searchTree[path]=(searchTree[path].action,beta,false);
                    return beta;
                }
                else
                {
                    float v=INF;
                    var nextAction=getNextAction(state);
                    
                    for(int i = 0; i < nextAction.Length; i++)
                    {
                        var action=nextAction[i];
                        (Action action, float value, bool isMaxPlayer) item=
                            (action,0.0F,true);
                        var _path=searchTree.AddChild(path,item);
                        getNextState(ref state,action);
                        float _v=Search(_path,ref state,alpha,beta);
                        getLastState(ref state,action);
                        v=MathF.Min(v,_v);
                        beta=MathF.Min(v,beta);
                        if (alpha >= beta)
                        {
                            searchTree[path]=(searchTree[path].action,beta,false);
                            return beta;
                        }
                    }
                    searchTree[path]=(searchTree[path].action,beta,false);
                    return beta;
                }
            }
        }
        /// <summary>
        /// 获取最优解
        /// </summary>
        /// <returns></returns>
        public Action GetAction()
        {
            Search(new TreePath(),ref RootState,-INF,INF);
            var actions=searchTree.GetChildValue(new TreePath());
            var root=searchTree[new TreePath()];
            if (root.isMaxPlayer == true)
            {
                Action? maxAction=default;
                float maxV=-INF;
                foreach(var item in actions)
                {
                    if (item.value >= maxV)
                    {
                        maxAction=item.action;
                        maxV=item.value;
                    }
                }
                if(maxAction==null) throw new Exception("Can't find the solution.Good luck");
                return maxAction;       
            }
            else
            {
                Action? minAction=default;
                float minV=INF;
                foreach(var item in actions)
                {
                    if (item.value <= minV)
                    {
                        minAction=item.action;
                        minV=item.value;
                    }
                }
                if(minAction==null) throw new Exception("Can't find the solution.Good luck");
                return minAction;     
            }
        }
    }
}