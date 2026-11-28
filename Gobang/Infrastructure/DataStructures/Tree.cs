using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Google.Protobuf.WellKnownTypes;

namespace Gobang.Infrastructure.DataStructures
{
    /// <summary>
    /// 树结构实现
    /// </summary>
    /// <typeparam name="T">节点数据类型,需为值类型</typeparam>
    public class TreeNode<T> 
        where T:struct
    {
        /// <summary>
        /// 本节点储存值
        /// </summary>
        public T Value;
        /// <summary>
        /// 本节点的父节点,其中根节点父节点为空
        /// </summary>
        public TreeNode<T>? FatherNode;
        /// <summary>
        /// 本节点子节点
        /// </summary>
        public List<TreeNode<T>> ChildNodes;
        private int depth;
        private bool isRoot;
        /// <summary>
        /// 指定父节点构造函数
        /// </summary>
        /// <param name="FatherNode">父节点</param>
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
        /// <summary>
        /// 给定值的构造函数(为根节点)
        /// </summary>
        /// <param name="value">值</param>
        public TreeNode(T value)
        {
            Value=value;
            depth=0;
            isRoot=true;
            ChildNodes=new List<TreeNode<T>>();
        }
        /// <summary>
        /// 给定值和父节点的构造函数
        /// </summary>
        /// <param name="FatherNode">父节点</param>
        /// <param name="value">值</param>
        public TreeNode(TreeNode<T>? FatherNode,T value)
        {
            Value=value;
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
        /// <summary>
        /// 默认构造函数(空根节点)
        /// </summary>
        public TreeNode()
        {
            Value=new T();
            depth=0;
            isRoot=true;
            ChildNodes=new List<TreeNode<T>>();
        }
        /// <summary>
        /// 访问本节点的第index个子节点(按加入顺序)
        /// </summary>
        /// <param name="index">索引</param>
        /// <exception cref="Exception">ChildIndex index out of range</exception>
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
        /// <summary>
        /// 深度
        /// </summary>
        public int Depth=>depth;
        /// <summary>
        /// 是否为根节点
        /// </summary>
        public bool IsRoot=>isRoot;
        /// <summary>
        /// 丢失父节点信息,把本节点设为根节点并更新子节点的depth
        /// </summary>
        /// <returns></returns>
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
        /// <summary>
        /// 更新本节点和所有子节点的depth
        /// </summary>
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
        /// <summary>
        /// 是否为叶子节点
        /// </summary>
        /// <returns></returns>
        public bool IsLeaf()
        {
            return ChildNodes.Count==0;
        }
        /// <summary>
        /// 添加一个子节点
        /// </summary>
        /// <param name="value">子节点的值</param>
        /// <returns></returns>
        public TreeNode<T> AddChild(T value)
        {
            TreeNode<T> node = new TreeNode<T>(this)
            {
                Value = value
            };
            ChildNodes.Add(node);
            return node;
        }
        /// <summary>
        /// 获得所有子节点的值(索引按加入顺序)
        /// </summary>
        /// <returns></returns>
        public List<T> GetChildValue()
        {
            return 
                (from item in ChildNodes
                 select item.Value).ToList();
        }
        /// <summary>
        /// 添加多个子节点
        /// </summary>
        /// <param name="values"></param>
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
        /// <summary>
        /// 展示树
        /// </summary>
        public void ShowTree()
        {
            ShowTree("");
        }
        /// <summary>
        /// 展示树
        /// </summary>
        /// <param name="treeNode"></param>
        public static void ShowTree(TreeNode<T> treeNode)
        {
            treeNode.ShowTree();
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