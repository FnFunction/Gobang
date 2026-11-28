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
        public record struct SearchNode(Action Action,float Value,bool IsMaxPlayer);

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
        public TreeNode<SearchNode> SearchTreeRoot;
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
            SearchTreeRoot=new TreeNode<SearchNode>();

            this.INF=INF;
        }
        /// <summary>
        /// 在根节点下选择动作
        /// </summary>
        /// <param name="action">动作</param>
        public void Select(Action action)
        {
            foreach(var item in SearchTreeRoot.ChildNodes)
            {
                if(item.Value.Action==action)
                {
                    SearchTreeRoot=item.SetAsRoot();
                    getNextState(ref RootState,action);
                    return;
                }
            }
            getNextState(ref RootState,action);
            SearchTreeRoot=new TreeNode<SearchNode>();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="path">本步搜索树路径</param>
        /// <param name="state">本步状态</param>
        /// <param name="alpha">Alpha</param>
        /// <param name="beta">Beta</param>
        /// <returns>本步值</returns>
        private float Search(TreeNode<SearchNode> thisTreeNode,ref State state,float alpha,float beta)
        {
            if(thisTreeNode.Depth==MaxDepth || isEnd(state) == true)
            {
                thisTreeNode.Value.Value=getValue(state);
            }
            SearchNode nowNode=thisTreeNode.Value;
            if (nowNode.IsMaxPlayer == true)
            {
                if (!thisTreeNode.IsLeaf())
                {
                    float v=-INF;
                    foreach(var item in thisTreeNode.ChildNodes)
                    {
                        getNextState(ref state,item.Value.Action);
                        float _v=Search(item,ref state,alpha,beta);
                        getLastState(ref state,item.Value.Action);
                        v=MathF.Max(v,_v);
                        alpha=MathF.Max(v,alpha);
                        if (alpha >= beta)
                        {
                            thisTreeNode.Value = new SearchNode(thisTreeNode.Value.Action,alpha,true);
                            return alpha;
                        }
                    }
                    thisTreeNode.Value = new SearchNode(thisTreeNode.Value.Action,alpha,true);
                    return alpha;
                }
                else
                {
                    float v=-INF;
                    var nextAction=getNextAction(state);
                    
                    for(int i = 0; i < nextAction.Length; i++)
                    {
                        var action=nextAction[i];
                        SearchNode item=new SearchNode(action,0.0F,false);
                        var child=thisTreeNode.AddChild(item);
                        getNextState(ref state,action);
                        float _v=Search(child,ref state,alpha,beta);
                        getLastState(ref state,action);
                        v=MathF.Max(v,_v);
                        alpha=MathF.Max(v,alpha);
                        if (alpha >= beta)
                        {
                            thisTreeNode.Value = new SearchNode(thisTreeNode.Value.Action,alpha,true);
                            return alpha;
                        }
                    }

                    thisTreeNode.Value = new SearchNode(thisTreeNode.Value.Action,alpha,true);
                    return alpha;
                }
            }
            else
            {
                if (!thisTreeNode.IsLeaf())
                {
                    float v=INF;
                    foreach(var item in thisTreeNode.ChildNodes)
                    {
                        getNextState(ref state,item.Value.Action);
                        float _v=Search(item,ref state,alpha,beta);
                        getLastState(ref state,item.Value.Action);
                        v=MathF.Min(v,_v);
                        beta=MathF.Min(v,beta);
                        if (alpha >= beta)
                        {
                            thisTreeNode.Value=new SearchNode(thisTreeNode.Value.Action,beta,false);
                            return beta;
                        }
                    }
                    thisTreeNode.Value=new SearchNode(thisTreeNode.Value.Action,beta,false);
                    return beta;
                }
                else
                {
                    float v=INF;
                    var nextAction=getNextAction(state);
                    
                    for(int i = 0; i < nextAction.Length; i++)
                    {
                        var action=nextAction[i];
                        SearchNode item=new SearchNode(action,0.0F,true);
                        var child=thisTreeNode.AddChild(item);
                        getNextState(ref state,action);
                        float _v=Search(child,ref state,alpha,beta);
                        getLastState(ref state,action);
                        v=MathF.Min(v,_v);
                        beta=MathF.Min(v,beta);
                        if (alpha >= beta)
                        {
                            thisTreeNode.Value=new SearchNode(thisTreeNode.Value.Action,beta,false);
                            return beta;
                        }
                    }
                    thisTreeNode.Value=new SearchNode(thisTreeNode.Value.Action,beta,false);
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
            Search(SearchTreeRoot,ref RootState,-INF,INF);
            TreeNode<SearchNode>? nodes=SearchTreeRoot.ChildNodes.MaxBy(t=>t.Value.Value);
            if(nodes==null) throw new Exception("Can't find best action for unknow reason");
            else
            {
                return nodes!.Value.Action;
            }
        }
    }
}