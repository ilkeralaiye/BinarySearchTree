using System.ComponentModel.Design.Serialization;
using System.Runtime.InteropServices;
using System.Xml.Linq;

namespace understandingTree {
    
    internal class TreeNode {
        public int data;
        public TreeNode leftChild;
        public TreeNode rightChild;

        public TreeNode(int data = 0, TreeNode leftChild = null, TreeNode rightChild = null) {
            this.data = data;
            this.leftChild = leftChild;
            this.rightChild = rightChild;
        }

        public void ShowData() { Console.WriteLine($"Data at current Tree: {this.data}"); }
    }
    
    internal class Tree {

        public TreeNode root;

        public Tree(TreeNode root) {
            this.root = root;
        }

        public void PreOrderTravel(TreeNode treeNode) {

            if (treeNode != null) {
                treeNode.ShowData();
                PreOrderTravel(treeNode.leftChild);
                PreOrderTravel(treeNode.rightChild);
            }

        }

        public void InOrderTravel(TreeNode treeNode) {

            if (treeNode != null) {
                InOrderTravel(treeNode.leftChild);
                treeNode.ShowData();
                InOrderTravel(treeNode.rightChild);
            }
        }

        public void PostOrderTravel(TreeNode treeNode) {

            if (treeNode != null) {
                PostOrderTravel(treeNode.leftChild);
                PostOrderTravel(treeNode.rightChild);
                treeNode.ShowData();
            }
        }

        public void Insert(int data) {

            TreeNode nodeToInsert = new TreeNode();
            nodeToInsert.data = data;

            if (this.root == null) {
                this.root = nodeToInsert;
            } else {

                bool isPlaced = false;
                TreeNode current = this.root;
                TreeNode parent;

                while (!isPlaced) {

                    parent = current;
                    if (nodeToInsert.data<current.data) {
                        current = current.leftChild;
                        if (current == null) {
                            parent.leftChild = nodeToInsert;
                            isPlaced = true;
                        }

                    } else {
                        current = current.rightChild;
                        if (current == null) {
                            parent.rightChild = nodeToInsert;
                            isPlaced = true;
                        }

                    }

                }

            }

        }

        public void Delete(int data) {
            root = DeleteRecursive(root, data);
        }

        private TreeNode DeleteRecursive(TreeNode node, int data) {

            if (node == null) {
                return node;
            }

            if (data < node.data) {
                node.leftChild = DeleteRecursive(node.leftChild, data);
            } else if (data > node.data) {
                node.rightChild = DeleteRecursive(node.rightChild, data);
            } else {

                if (node.leftChild == null) {
                    return node.rightChild;
                } else if (node.rightChild == null) {
                    return node.leftChild;
                }

                node.data = MinValue(node.rightChild);
                node.rightChild = DeleteRecursive(node.rightChild, node.data);
            }
            return node;
        }

        private int MinValue(TreeNode node) {

            while (node.leftChild != null) {
                node = node.leftChild;
            }
            return node.data;
        }

    }
    
    
    
    
    
    internal class Program {
        static void Main(string[] args) {

            Tree myTree = new Tree(null);

            int[] values = { 45, 27, 51, 13, 38, 48, 71, 7, 33, 39, 37 };

            foreach (var val in values) {
                myTree.Insert(val);
            }

            Console.WriteLine("Preorder mode:");
            myTree.PreOrderTravel(myTree.root);

            Console.WriteLine("\n\nInorder mode:");
            myTree.InOrderTravel(myTree.root);

            Console.WriteLine("\n\nPostorder mode:");
            myTree.PostOrderTravel(myTree.root);

            Console.WriteLine("\n\n After adding 56:");
            myTree.Insert(56);
            Console.WriteLine("Inorder mode:");
            myTree.InOrderTravel(myTree.root);

            Console.WriteLine("\n\n After deleting 38:");
            myTree.Delete(38);
            Console.WriteLine("Inorder mode:");
            myTree.InOrderTravel(myTree.root);


        }
    }
}
