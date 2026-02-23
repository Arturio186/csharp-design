using System;
using System.Collections;
using System.Collections.Generic;

namespace Generics.BinaryTrees
{
    public class BinaryTree<T> : IEnumerable<T> 
        where T : IComparable<T>
    {
        public T Value { get; private set; }
        public BinaryTree<T> Left { get; private set; }
        public BinaryTree<T> Right { get; private set; }
        private bool isValueInit = false;
        
        public void Add(T value)
        {
            if (!isValueInit)
            {
                Value = value;
                isValueInit = true;
            }
            else
            {
                if (Value.CompareTo(value) == -1)
                {
                    if (Right == null)
                        Right = new BinaryTree<T>();

                    Right.Add(value);
                }
                else
                {
                    if (Left == null)
                        Left = new BinaryTree<T>();

                    Left.Add(value);
                }
            }  
        }
        
        public IEnumerator<T> GetEnumerator()
        {
            if (Left != null)
            {
                foreach (T value in Left)
                {
                    yield return value;
                }
            }

            if (isValueInit) 
                yield return Value;


            if (Right != null)
            {
                foreach (T value in Right)
                {
                    yield return value;
                }
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.GetEnumerator();
        }
    }

    public static class BinaryTree
    { 
        public static BinaryTree<T> Create<T>(params T[] elements)
            where T : IComparable<T>
        {
            BinaryTree<T> result = new BinaryTree<T>();

            foreach (T element in elements)
            {
                result.Add(element);
            }

            return result;
        }
    }
}
