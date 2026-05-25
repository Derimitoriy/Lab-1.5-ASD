using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_1._5_ASD
{
    public class BSTNode
    {
        public int Key { get; set; }          
        public Student Data { get; set; }
        public BSTNode Left { get; set; }
        public BSTNode Right { get; set; }

        public BSTNode(Student student)
        {
            Data = student;
            Key = student.AVG_Score;
            Left = null;
            Right = null;
        }
    }

    public class BinarySearchTree
    {
        private BSTNode root;

        public void Insert(Student student)
        {
            root = InsertRec(root, student);
        }

        private BSTNode InsertRec(BSTNode node, Student student)
        {
            if (node == null)
                return new BSTNode(student);

            if (student.AVG_Score < node.Key)
                node.Left = InsertRec(node.Left, student);
            else
                node.Right = InsertRec(node.Right, student);

            return node;
        }


        public void RotateRight()
        {
            if (root != null)
                root = RotateRight(root);
        }

        public void RotateLeft()
        {
            if (root != null)
                root = RotateLeft(root);
        }
        private BSTNode RotateRight(BSTNode y)
        {
            BSTNode x = y.Left;
            y.Left = x.Right;
            x.Right = y;
            return x;
        }

        private BSTNode RotateLeft(BSTNode x)
        {
            BSTNode y = x.Right;
            x.Right = y.Left;
            y.Left = x;
            return y;
        }
    }
}
