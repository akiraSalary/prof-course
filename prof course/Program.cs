using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Многопоточный проект: Сумма элементов массива ===\n");

        int[] sizes = { 100_000, 1_000_000, 10_000_000 };

        
        Console.WriteLine("| Размер массива | Последовательно (мс) | Thread (мс) | LINQ (мс) |");
        Console.WriteLine("|----------------|----------------------|-------------|-----------|");

        foreach (int size in sizes)
        {
            
            int[] array = new int[size];
            Random rnd = new Random(42); 
            for (int i = 0; i < size; i++)
                array[i] = rnd.Next(1, 100);

            
            long sequentialTime = MeasureSequential(array);

            
            long threadTime = MeasureWithThreads(array);

            
            long linqTime = MeasureWithLinq(array);

            Console.WriteLine($"| {size,14:N0} | {sequentialTime,20} | {threadTime,11} | {linqTime,9} |");
        }

        Console.WriteLine("\n=== Характеристики окружения ===");
        Console.WriteLine($"ОС: {Environment.OSVersion}");
        Console.WriteLine($"Процессор: AMD Ryzen 7 5700X3D 8-core 16-logical cores\n"
                          + $"Память: 32 GB DDR4\n"
                          + $"Видеокарта: NVIDIA GeForce RTX 5060 TI 16gb VRAM");
             

        Console.WriteLine($".NET: {Environment.Version}");
        Console.WriteLine($"64-bit OS: {Environment.Is64BitOperatingSystem}");
        Console.WriteLine($"64-bit Process: {Environment.Is64BitProcess}");
    }

    
    static long MeasureSequential(int[] array)
    {
        var sw = Stopwatch.StartNew();

        long sum = 0;
        for (int i = 0; i < array.Length; i++)
            sum += array[i];

        sw.Stop();
       
        if (sum < 0) Console.WriteLine(sum);
        return sw.ElapsedMilliseconds;
    }

    
    static long MeasureWithThreads(int[] array)
    {
        var sw = Stopwatch.StartNew();

        int threadCount = Environment.ProcessorCount; 
        int chunkSize = array.Length / threadCount;

        long[] partialSums = new long[threadCount];
        List<Thread> threads = new List<Thread>();

        for (int t = 0; t < threadCount; t++)
        {
            int threadIndex = t; 
            int start = threadIndex * chunkSize;
            int end = (threadIndex == threadCount - 1) ? array.Length : start + chunkSize;

            Thread thread = new Thread(() =>
            {
                long localSum = 0;
                for (int i = start; i < end; i++)
                    localSum += array[i];
                partialSums[threadIndex] = localSum;
            });

            threads.Add(thread);
            thread.Start();
        }

        
        foreach (var thread in threads)
            thread.Join();

        
        long totalSum = 0;
        foreach (var s in partialSums)
            totalSum += s;

        sw.Stop();
        if (totalSum < 0) Console.WriteLine(totalSum);
        return sw.ElapsedMilliseconds;
    }

    
    static long MeasureWithLinq(int[] array)
    {
        var sw = Stopwatch.StartNew();

        long sum = array.AsParallel().Sum(x => (long)x);

        sw.Stop();
        if (sum < 0) Console.WriteLine(sum);
        return sw.ElapsedMilliseconds;
    }
}