using System;
using System.Collections.Generic;
using System.Linq;

namespace Delegates.PairsAnalysis
{
    public static class Analysis
    {
        public static int FindMaxPeriodIndex(params DateTime[] data)
        {
            return data.Pairs()
                .Select(tuple => (tuple.Item2 - tuple.Item1).TotalSeconds)
                .MaxIndex();
        }

        public static double FindAverageRelativeDifference(params double[] data)
        {
            return data.Pairs()
                .Select(tuple => (tuple.Item2 - tuple.Item1) / tuple.Item1)
                .Average();
        }

        public static IEnumerable<Tuple<T,T>> Pairs<T>(this IEnumerable<T> sequence)
        {
            T first = default(T);
            bool isFirstIteration = true;

            foreach(T element in sequence)
            {
                if (isFirstIteration)
                {
                    first = element;
                    isFirstIteration = false;
                    continue;
                }

                yield return Tuple.Create(first, element);
                first = element;
            }

            if (isFirstIteration)
                throw new InvalidOperationException();
        }

        public static int MaxIndex<T>(this IEnumerable<T> sequence)
            where T : IComparable<T>
        {
            T maxValue = default(T);
            int result = 0;
            
            int iteration = 0;

            foreach (T element in sequence)
            {
                if (iteration == 0)
                {
                    maxValue = element;
                    iteration++;
                    continue;
                }

                if (element.CompareTo(maxValue) == 1)
                {
                    maxValue = element;
                    result = iteration;
                }

                iteration++;
            }

            if (iteration == 0)
                throw new InvalidOperationException();

            return result;
        }
    }
}