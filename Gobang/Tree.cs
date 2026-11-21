using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Google.Protobuf.WellKnownTypes;

namespace Gobang
{
    public class TreePath : List<int>
    {
        public override bool Equals(object? obj)
        {
            if(obj is List<int> ints) return this.SequenceEqual(ints);
            if(obj is TreePath treePath)    return this.SequenceEqual(treePath);
            return Object.ReferenceEquals(this,obj);     
        }
        public override int GetHashCode()
        {
            int hash=0,t=1;
            foreach(int n in this)
            {
                hash+=n*t;
                t*=10;
            }
            return hash;
        }
        public TreePath(IEnumerable<int> items):base(items){ }
        public TreePath():base(){}
        public TreePath(int capacity):base(capacity){}
    }
    public class Tree<T>
    {
        private Dictionary<TreePath,T> tree;
        public int Depth;
        public Tree(T root)
        {
            tree=new Dictionary<TreePath, T>();
            tree[new TreePath()]=root;
        }
        public Tree(int size,T root)
        {
            tree=new Dictionary<TreePath, T>();
            tree[new TreePath()]=root;
        }
        public Tree(in Tree<T> otherTree,TreePath path)
        {
            tree=new Dictionary<TreePath, T>();
            tree[new TreePath()]=otherTree[path];
            foreach(var keyValuePair in otherTree.GetAllNode())
            {
                var _path=keyValuePair.path;
                if (MathPlus.ListMatch(_path, path, 0))
                {
                    _path.RemoveRange(0,path.Count);
                    tree[_path]=keyValuePair.value;
                }
            }
        }
        public T this[TreePath path]
        {
            get
            {
                    return tree[path];

            }
            set
            {
                    tree[path]=value;
            }
        }
        public void DeleteTree(TreePath path)
        {
            foreach(var keyValuePair in tree)
            {
                if (MathPlus.ListMatch(keyValuePair.Key, path, 0) == true)
                {
                    tree.Remove(keyValuePair.Key);
                }
            }
        }

        /// <summary>
        /// 给tree的path位置的节点新增子节点
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public TreePath AddChild(TreePath path,T value)
        {
            if(tree.ContainsKey(path)==false)   throw new NullReferenceException("Can't find treePath");
            int pathLength=path.Count;
            TreePath childPath=[.. path, 0];
            while (tree.ContainsKey(childPath) == true)
            {
                childPath[pathLength]++;
            }
            tree[childPath]=value;
            return childPath;
        }
        /// <summary>
        /// 在指定位置插入子树(会替换指定位置元素)
        /// </summary>
        /// <param name="path"></param>
        /// <param name="childTree"></param>
        /// <returns></returns>
        public void AddChildTree(TreePath path,Tree<T> childTree)
        {
            if(tree.ContainsKey(path)==false)   throw new NullReferenceException("Can't find treePath");
            DeleteTree(path);
            List<(TreePath path,T value)> allChildTreePath=childTree.GetAllNode();
            foreach(var item in allChildTreePath)
            {
                TreePath _path=item.path;
                _path.AddRange(path);
                tree[_path]=item.value;
            }
            return;
        }
        public List<(TreePath path,T value)> GetAllNode()
        {
            List<(TreePath path,T value)> allNode=new List<(TreePath path, T value)>();
            foreach(var keyValuePair in tree)
            {
                allNode.Add((keyValuePair.Key,keyValuePair.Value));
            }
            return allNode;
        }
        public List<TreePath> GetAllTreePath()
        {
            List<TreePath> allTreePath=new List<TreePath>();
            foreach(var keyValuePair in tree)
            {
                allTreePath.Add(keyValuePair.Key);
            }
            return allTreePath;
        }
        /// <summary>
        /// 获取path位置的子树（根节点是path）
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public Tree<T> GetChildTree(TreePath path)
        {
            return new Tree<T>(this,path);
        }
        public List<TreePath> GetChildPath(TreePath path)
        {
            List<TreePath> treePaths=new List<TreePath>();
            int num=0;
            TreePath _path=[..path,num];
            while (tree.ContainsKey(_path))
            {
                num++;
                treePaths.Add(_path);
                _path=[..path,num];
            }
            return treePaths;
        }
        public List<T> GetChildValue(TreePath path)
        {
            List<T> treeV=new List<T>();
            int num=0;
            TreePath _path=[..path,num];
            while (tree.ContainsKey(_path))
            {
                num++;
                treeV.Add(tree[_path]);
                _path=[..path,num];
            }
            return treeV;
        }
        public bool IsLeaf(TreePath path)
        {
            TreePath _path=[..path,0];
            return !tree.ContainsKey(_path);
        }
        public List<(TreePath treePath,T value)> GetChildNode(TreePath path)
        {
            List<(TreePath treePath,T value)> nodes=new List<(TreePath treePath, T value)>();
            int num=0;
            TreePath _path=[..path,num];
            while (tree.ContainsKey(_path))
            {
                num++;
                nodes.Add((_path,tree[_path]));
                _path=[..path,num];
            }
            return nodes;
        }
    }
}