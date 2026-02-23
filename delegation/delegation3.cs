using System.Collections.Generic;

namespace Delegates.TreeTraversal
{
    public static class Traversal
    {
        private delegate bool LogicalExpressionDelegate<Tin>(Tin root);
        private delegate IEnumerable<Tin> ChildrenNodesDelegate<Tin>(Tin root);
        private delegate IEnumerable<Tout> CurrentValuesDelegate<Tin, Tout>(Tin root);

        private static IEnumerable<Tout> RunTree<Tin, Tout>(
            Tin root,
            LogicalExpressionDelegate<Tin> logicalExpression,
            ChildrenNodesDelegate<Tin> childrenNodes,
            CurrentValuesDelegate<Tin, Tout> currentValues
            )
        {
            if (logicalExpression(root))
            {
                foreach (Tout value in currentValues(root))
                {
                    yield return value;
                }
            }

            foreach (Tin node in childrenNodes(root))
            {
                IEnumerable<Tout> nodeValues = RunTree(node, logicalExpression, childrenNodes, currentValues);

                foreach (Tout value in nodeValues)
                {
                    yield return value;
                }
            }
        }

        public static IEnumerable<Product> GetProducts(ProductCategory root)
        {
            return RunTree<ProductCategory, Product>(
                    root,
                    node => node.Products.Count != 0,
                    parent => parent.Categories,
                    current => current.Products
                );
        }

        public static IEnumerable<Job> GetEndJobs(Job root)
        {
            return RunTree<Job, Job>(
                    root,
                    node => node.Subjobs.Count == 0,
                    parent => parent.Subjobs,
                    current => new Job[] { current }
                );
        }

        public static IEnumerable<T> GetBinaryTreeValues<T>(BinaryTree<T> root)
        {
            return RunTree<BinaryTree<T>, T>(
                    root,
                    node => node.Left == null && node.Right == null,
                    parent => GetChildrenBinaryTree<T>(parent),
                    current => new T[] { current.Value }
                );
        }

        private static List<BinaryTree<T>> GetChildrenBinaryTree<T>(BinaryTree<T> parent)
        {
            List<BinaryTree<T>> result = new List<BinaryTree<T>>();

            if (parent.Left != null)
                result.Add(parent.Left);

            if (parent.Right != null)
                result.Add(parent.Right);

            return result;
        }
    }
}