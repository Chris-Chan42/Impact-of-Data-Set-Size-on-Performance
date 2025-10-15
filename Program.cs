using System.CodeDom.Compiler;
using System;
using System.Diagnostics;
using System.Numerics;
using System.Reflection;
using System.Collections.Concurrent;

namespace Impact_of_Data_Set_Size_on_Performance
{
    class Program
    {
        static void Main()
        {
            
            int[] largeArr = GenerateRandomArray(100000, 1, 1000);

            
            TestSort("Bubble Sort", BubbleSort, largeArr);
            TestSort("Insertion Sort", InsertionSort, largeArr);
            TestSort("Merge Sort", MergeSort, largeArr);
            TestSort("Quick Sort", QuickSort, largeArr);
        }

        // Sort Testing Method
        static void TestSort(string name, Func<int[], int[]> sortMethod, int[] originalArray)
        {
            int[] arrCopy = new int[originalArray.Length];
            Array.Copy(originalArray, arrCopy, originalArray.Length);

            Stopwatch stopwatch = Stopwatch.StartNew();
            arrCopy = sortMethod(arrCopy);
            stopwatch.Stop();

            Console.WriteLine($"Algorithm: {name} | Time Taken: {stopwatch.ElapsedMilliseconds} ms");
        }

        // ====== SORTING ALGORITHMS ======

        // Bubble Sort
        static int[] BubbleSort(int[] arr)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }
            return arr;
        }

        // Insertion Sort
        static int[] InsertionSort(int[] arr)
        {
            for (int i = 1; i < arr.Length; i++)
            {
                int key = arr[i];
                int j = i - 1;
                while (j >= 0 && arr[j] > key)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = key;
            }
            return arr;
        }

        // Merge Sort
        static int[] MergeSort(int[] arr)
        {
            if (arr.Length <= 1)
                return arr;

            int mid = arr.Length / 2;
            int[] left = new int[mid];
            int[] right = new int[arr.Length - mid];

            Array.Copy(arr, 0, left, 0, mid);
            Array.Copy(arr, mid, right, 0, arr.Length - mid);

            left = MergeSort(left);
            right = MergeSort(right);

            return Merge(left, right);
        }

        static int[] Merge(int[] left, int[] right)
        {
            int[] result = new int[left.Length + right.Length];
            int i = 0, j = 0, k = 0;

            while (i < left.Length && j < right.Length)
            {
                if (left[i] <= right[j])
                    result[k++] = left[i++];
                else
                    result[k++] = right[j++];
            }

            while (i < left.Length)
                result[k++] = left[i++];

            while (j < right.Length)
                result[k++] = right[j++];

            return result;
        }

        // Quick Sort
        static int[] QuickSort(int[] arr)
        {
            QuickSortHelper(arr, 0, arr.Length - 1);
            return arr;
        }

        static void QuickSortHelper(int[] arr, int low, int high)
        {
            if (low < high)
            {
                int pivotIndex = Partition(arr, low, high);
                QuickSortHelper(arr, low, pivotIndex - 1);
                QuickSortHelper(arr, pivotIndex + 1, high);
            }
        }

        static int Partition(int[] arr, int low, int high)
        {
            int pivot = arr[high];
            int i = low - 1;

            for (int j = low; j < high; j++)
            {
                if (arr[j] < pivot)
                {
                    i++;
                    int temp = arr[i];
                    arr[i] = arr[j];
                    arr[j] = temp;
                }
            }

            int temp1 = arr[i + 1];
            arr[i + 1] = arr[high];
            arr[high] = temp1;

            return i + 1;
        }

        // Generate random array
        static int[] GenerateRandomArray(int length, int minValue, int maxValue)
        {
            Random rand = new Random();
            int[] array = new int[length];
            for (int i = 0; i < length; i++)
            {
                array[i] = rand.Next(minValue, maxValue);
            }
            return array;
        }
    }
}

//Quick Sort: Averaged 20-17 ms, the fastest of the four algorithms tested. It's divide and Conquer approach really pays off with larger data sets.

//Merge Sort: Averaged 25-22 ms, also very efficient for larger data sets due to its divide and conquer strategy. Slightly slower than Quick Sort in this implementation.

// Bubble Sort: Averaged 32200-34500 ms, significantly slower due to it being a simpiler sort method, would be better suited for smaller data sets.

//Insertion Sort: Averaged 8200-8900 ms, faster than Bubble Sort but still not ideal for large data sets compared to the more advanced algorithms.