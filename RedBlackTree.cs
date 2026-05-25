using System;

namespace Lab_1._5_ASD
{
    public enum NodeColor
    {
        Red,
        Black
    }

    public class RBNode
    {
        public int Key { get; set; }
        public Student Data { get; set; }
        public RBNode Left { get; set; }
        public RBNode Right { get; set; }
        public RBNode Parent { get; set; }    
        public NodeColor Color { get; set; }

        public RBNode(Student student)
        {
            Data = student;
            Key = student.AVG_Score;
            Color = NodeColor.Red;
        }
    }

    public class BinaryTree2
    {
        private RBNode root;

        public void Insert(Student student)
        {
            RBNode newNode = new RBNode(student);
            root = BSTInsert(root, newNode);   
            FixInsert(newNode);               
        }

        private RBNode BSTInsert(RBNode root, RBNode newNode)
        {
            if (root == null)
                return newNode;

            if (newNode.Key < root.Key)
            {
                root.Left = BSTInsert(root.Left, newNode);
                root.Left.Parent = root;
            }
            else 
            {
                root.Right = BSTInsert(root.Right, newNode);
                root.Right.Parent = root;
            }
            return root;
        }

        private void FixInsert(RBNode node)
        {
            RBNode parent = null;
            RBNode grandparent = null;

            while (node != root && node.Parent != null && node.Parent.Color == NodeColor.Red)
            {
                parent = node.Parent;
                grandparent = parent.Parent;

                if (parent == grandparent.Left)
                {
                    RBNode uncle = grandparent.Right;

                    if (uncle != null && uncle.Color == NodeColor.Red)
                    {
                        grandparent.Color = NodeColor.Red;
                        parent.Color = NodeColor.Black;
                        uncle.Color = NodeColor.Black;
                        node = grandparent;
                    }
                    else
                    {
                        if (node == parent.Right)
                        {
                            RotateLeft(parent);
                            node = parent;
                            parent = node.Parent;
                        }
                        RotateRight(grandparent);
                        NodeColor temp = parent.Color;
                        parent.Color = grandparent.Color;
                        grandparent.Color = temp;
                        node = parent;
                    }
                }
                else
                {
                    RBNode uncle = grandparent.Left;

                    if (uncle != null && uncle.Color == NodeColor.Red)
                    {
                        grandparent.Color = NodeColor.Red;
                        parent.Color = NodeColor.Black;
                        uncle.Color = NodeColor.Black;
                        node = grandparent;
                    }
                    else
                    {
                        if (node == parent.Left)
                        {
                            RotateRight(parent);
                            node = parent;
                            parent = node.Parent;
                        }
                        RotateLeft(grandparent);
                        NodeColor temp = parent.Color;
                        parent.Color = grandparent.Color;
                        grandparent.Color = temp;
                        node = parent;
                    }
                }
            }
            root.Color = NodeColor.Black;
        }

        public Student Search(int key)
        {
            RBNode current = root;
            while (current != null)
            {
                if (key == current.Key)
                    return current.Data;
                else if (key < current.Key)
                    current = current.Left;
                else
                    current = current.Right;
            }
            return null;
        }

        private void RotateLeft(RBNode x)
        {
            RBNode y = x.Right;
            x.Right = y.Left;
            if (y.Left != null)
                y.Left.Parent = x;
            y.Parent = x.Parent;
            if (x.Parent == null)
                root = y;
            else if (x == x.Parent.Left)
                x.Parent.Left = y;
            else
                x.Parent.Right = y;
            y.Left = x;
            x.Parent = y;
        }

        private void RotateRight(RBNode y)
        {
            RBNode x = y.Left;
            y.Left = x.Right;
            if (x.Right != null)
                x.Right.Parent = y;
            x.Parent = y.Parent;
            if (y.Parent == null)
                root = x;
            else if (y == y.Parent.Left)
                y.Parent.Left = x;
            else
                y.Parent.Right = x;
            x.Right = y;
            y.Parent = x;
        }
    }
}