using System;
using System.Diagnostics;
using System.Linq;

namespace Lab6_WinForms
{
    public class ArrayUtils
    {
        private int[] _array;
        private Random rnd = new Random();

        public int[] Array => _array;

        public ArrayUtils() => _array = CreateArray(10);

        public ArrayUtils(int size)
        {
            if (size <= 0) throw new ArgumentException("Размер массива должен быть > 0");
            _array = CreateArray(size);
        }

        public void GenerateNewArray(int size)
        {
            if (size <= 0) size = 10;
            _array = CreateArray(size);
        }

        private int[] CreateArray(int size)
        {
            int[] arr = new int[size];
            for (int i = 0; i < size; i++)
                arr[i] = rnd.Next(-100, 101);
            return arr;
        }

        private int[] CreateArrayCopy(int[] array)
        {
            int[] copy = new int[array.Length];
            System.Array.Copy(array, copy, array.Length);
            return copy;
        }

        public (int[] sorted, long ms) GnomeSort()
        {
            int[] arr = CreateArrayCopy(_array);
            Stopwatch sw = Stopwatch.StartNew();

            int i = 0;
            while (i < arr.Length)
            {
                if (i == 0 || arr[i] >= arr[i - 1])
                    i++;
                else
                {
                    int temp = arr[i];
                    arr[i] = arr[i - 1];
                    arr[i - 1] = temp;
                    i--;
                }
            }

            sw.Stop();
            return (arr, sw.ElapsedMilliseconds);
        }

        public (int[] sorted, long ms) ShellSort()
        {
            int[] arr = CreateArrayCopy(_array);
            Stopwatch sw = Stopwatch.StartNew();

            int n = arr.Length;
            for (int gap = n / 2; gap > 0; gap /= 2)
            {
                for (int i = gap; i < n; i++)
                {
                    int temp = arr[i];
                    int j;
                    for (j = i; j >= gap && arr[j - gap] > temp; j -= gap)
                        arr[j] = arr[j - gap];
                    arr[j] = temp;
                }
            }

            sw.Stop();
            return (arr, sw.ElapsedMilliseconds);
        }

        public int Max() => _array.Max();
        public int Min() => _array.Min();
        public double Average() => _array.Average();
    }
}
