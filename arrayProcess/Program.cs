using System;

namespace arrayProcess
{
    class Program
    {   public static int sumOfElements(int [] arr)
        {
            int sum = 0;
            foreach(int a in arr)
            {
                sum += a;
            }

            return sum;
        }

        public static double averageOfArray(int [] arr)
        {
            return (double)sumOfElements(arr) / arr.Length;
        }

        public static (int, int) sumBySign(int[] arr)
        {
            int positiveSum = 0, negativeSum = 0;
            foreach(int a in arr)
            {

                if (a < 0)
                {
                    negativeSum += a;
                }
                else
                {
                    positiveSum += a;
                }
            }
            return (positiveSum, negativeSum);
        }

        public static (int, int) sumByParity(int[] arr)
        {
            int sumOfOdds = 0, sumOfEvens = 0;
            for (int i = 0; i < arr.Length; i += 2)
                sumOfOdds += arr[i];
            for (int i = 1; i < arr.Length; i += 2)
                sumOfEvens += arr[i];

            return (sumOfOdds, sumOfEvens);
        }

        public static (int, int) minMaxOfArr(int[] arr, out int min, out int max)
        {
            min = max = arr[0];
            int minIndex = 0, maxIndex = 0;
            for(int i = 1; i < arr.Length; i++)
            {
                if (arr[i] > max)
                {
                    max = arr[i];
                    maxIndex = i;
                }

                if (arr[i] < min)
                {
                    min = arr[i];
                    minIndex = i;
                }
            }

            Console.WriteLine("Minimal element in array is {0} with index {1}, maximim element is {2} with index {3}",
                                min, minIndex, max, maxIndex);

            if (minIndex < maxIndex)
                return (minIndex, maxIndex);
            else
                return (maxIndex, minIndex);
        }

        public static bool multiplyElements(int[] arr, out int? product)
        {
            bool result = false;
            (int leftIndex, int rightIndex) = minMaxOfArr(arr, out _, out _);
            if (rightIndex > leftIndex + 1)
            {
                product = 1;
                for (int i = leftIndex + 1; i < rightIndex; i++)
                {
                    product *= arr[i];
                }
                result = true;

            }
            else
            {
                product = null;
                Console.WriteLine("There is no elements between minimum and maximum");
            }
            
            return result;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter an array (use Space to separate)");
            string tmp = Console.ReadLine();
            int len = tmp.Split().Length;
            int[] arrToProcess = new int[len];
            try
            {
                for (int i = 0; i < len; i++)
                {
                    arrToProcess[i] = int.Parse(tmp.Split()[i]);
                }

                Console.WriteLine("Sum of elements {0}", sumOfElements(arrToProcess));
                Console.WriteLine("Average of elements {0:n3}", averageOfArray(arrToProcess));
                Console.WriteLine("Sum of positive elements {0}, sum of negative elements {1}",
                                sumBySign(arrToProcess).Item1, sumBySign(arrToProcess).Item2);

                Console.WriteLine("Sum of odds {0}, sum of evens {1} (numeration starts with 1)",
                             sumByParity(arrToProcess).Item1, sumByParity(arrToProcess).Item2);
                if (multiplyElements(arrToProcess, out int? product))
                {
                    Console.WriteLine("Product of elements between min and max (excluding both) {0}", product);
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Enter only integer numbers");
            }
                       
        }
    }
}
