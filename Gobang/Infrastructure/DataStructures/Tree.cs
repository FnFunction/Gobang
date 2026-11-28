using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Google.Protobuf.WellKnownTypes;

namespace Gobang.Infrastructure.DataStructures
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
            isRoot=true;
            FatherNode=null;
            foreach(var item in ChildNodes)
            {
                item.ResetDepth();
            }
            return this;
        }
        public void ResetDepth()
        {
            if (!isRoot)
            {
                depth=FatherNode!.Depth+1;

                foreach(var item in ChildNodes)
                {
                    item.ResetDepth();
                }
            }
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
        public void AddChild(params T[] values)
        {
            foreach(var item in values)
            {
                AddChild(item);
            }
        }
        public override string ToString()
        {
            return $" TreeNode: Value:{Value},Depth:{depth},ChildNum:{ChildNodes.Count} ";
        }
        public void ShowTree()
        {
            ShowTree("");
        }
        private void ShowTree(string prefix)
        {
            Console.WriteLine(ToString());
            if (!IsLeaf())
            {
                for(int i = 0; i < ChildNodes.Count - 1; i++)
                {
                    Console.Write(prefix+"   ├──");
                    ChildNodes[i].ShowTree(prefix+"   |  ");
                }
                Console.Write(prefix+"   └──");
                ChildNodes[ChildNodes.Count - 1].ShowTree(prefix+"      ");
            }
        }
    }
}