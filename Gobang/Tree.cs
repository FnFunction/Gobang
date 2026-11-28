using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Google.Protobuf.WellKnownTypes;

namespace Gobang
{
    public class TreeNode<T> where T:new()
    {
        public T Value;
        public TreeNode<T>? FatherNode;
        public List<TreeNode<T>> ChildNodes;
        private int depth;
        private bool isRoot;
        public TreeNode(TreeNode<T>? FatherNode)
        {
            Value=new T();
            if (FatherNode == null)
            {
                depth=0;
                isRoot=true;
            }
            else
            {
                this.FatherNode=FatherNode;
                depth=FatherNode.Depth+1;
                isRoot=false;
            } 
            ChildNodes=new List<TreeNode<T>>();
        }
        public TreeNode()
        {
            Value=new T();
            depth=0;
            isRoot=true;
            ChildNodes=new List<TreeNode<T>>();
        }
        public TreeNode<T> this[int index]
        {
            get
            {
                if(index>=ChildNodes.Count) throw new Exception($"ChildIndex index {index} out of range");
                return ChildNodes[index];
            }
            set
            {
                if(index>=ChildNodes.Count) throw new Exception($"ChildIndex index {index} out of range");
                ChildNodes[index]=value;
            }
        }
        public int Depth=>depth;
        public bool IsRoot=>isRoot;
        public TreeNode<T> SetAsRoot()
        {
            depth=0;
            isRoot=false;
            FatherNode=null;
            return this;
        }
        public bool IsLeaf()
        {
            return ChildNodes.Count==0;
        }
        public TreeNode<T> AddChild(T value)
        {
            TreeNode<T> node = new TreeNode<T>(this)
            {
                Value = value
            };
            ChildNodes.Add(node);
            return node;
        }
        public List<T> GetChildValue()
        {
            return 
                (from item in ChildNodes
                 select item.Value).ToList();
        }
    }
}