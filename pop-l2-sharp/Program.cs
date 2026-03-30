using System;
using System.Threading;

class Program
{
    static int globalMin = int.MaxValue;
    static int globalMinIndex = -1;
    static readonly object syncRoot = new object();
    static void Main(string[] args)
    {
        int arraySize = 10_000_000;
        int numThreads = 4;
        int[] array = new int[arraySize];
        Random random = new Random();
        for (int i = 0; i < arraySize; i++) {
            array[i] = random.Next(1, 10000);
        }
        int negativeIndex = random.Next(arraySize);
        array[negativeIndex] = -777;
        Console.WriteLine($"Очікуваний мінімум {array[negativeIndex]} за індексом {negativeIndex}");
        Thread[] threads = new Thread[numThreads];
        int chunkSize = arraySize / numThreads;
        for (int i = 0; i < numThreads; i++)
        {
            int threadIndex = i; 
            int startIndex = threadIndex * chunkSize;
            int endIndex = (threadIndex == numThreads - 1) ? arraySize : (threadIndex + 1) * chunkSize;
            threads[i] = new Thread(() => FindMin(array, startIndex, endIndex));
            threads[i].Start();
        }
        for (int i = 0; i < numThreads; i++)
        {
            threads[i].Join();
        }
        Console.WriteLine($"Знайдений мінімум: {globalMin}");
        Console.WriteLine($"Індекс мінімуму: {globalMinIndex}");
    }
    static void FindMin(int[] array, int startIndex, int endIndex)
    {
        int localMin = int.MaxValue;
        int localMinIndex = -1;
        for (int i = startIndex; i < endIndex; i++)
        {
            if (array[i] < localMin)
            {
                localMin = array[i];
                localMinIndex = i;
            }
        }
        lock (syncRoot)
        {
            if (localMin < globalMin)
            {
                globalMin = localMin;
                globalMinIndex = localMinIndex;
            }
        }
    }
}