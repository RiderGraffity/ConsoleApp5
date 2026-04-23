using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

class Program
{
    static int[] dataset = new int[10000];
    static int max;
    static int min;
    static double average;

    static void Main()
    {
        Console.WriteLine("1,2,3");

        Console.Write("Enter start of range: ");
        int start = int.Parse(Console.ReadLine());

        Console.Write("Enter end of range: ");
        int end = int.Parse(Console.ReadLine());

        Console.Write("Enter number of threads: ");
        int threadCount = int.Parse(Console.ReadLine());

        List<Thread> rangeThreads = new List<Thread>();

        for (int i = 0; i < threadCount; i++)
        {
            int threadId = i + 1;
            Thread t = new Thread(() => DisplayRange(start, end, threadId));
            rangeThreads.Add(t);
            t.Start();
        }

        foreach (var t in rangeThreads) t.Join();

        Console.WriteLine("4,5");

        Random rand = new Random();
        for (int i = 0; i < dataset.Length; i++)
        {
            dataset[i] = rand.Next(1, 100001);
        }

        Thread maxThread = new Thread(() => max = dataset.Max());
        Thread minThread = new Thread(() => min = dataset.Min());
        Thread avgThread = new Thread(() => average = dataset.Average());

        maxThread.Start();
        minThread.Start();
        avgThread.Start();

        maxThread.Join();
        minThread.Join();
        avgThread.Join();

        Console.WriteLine($"Calculated Max: {max}");
        Console.WriteLine($"Calculated Min: {min}");
        Console.WriteLine($"Calculated Average: {average}");

        Thread fileThread = new Thread(ExportResults);
        fileThread.Start();
        fileThread.Join();

        Console.WriteLine("Data and results have been saved to 'output.txt'.");
    }

    static void DisplayRange(int start, int end, int id)
    {
        for (int i = start; i <= end; i++)
        {
            Console.WriteLine($"[Thread {id}] Value: {i}");
        }
    }

    static void ExportResults()
    {
        using (StreamWriter writer = new StreamWriter("output.txt"))
        {
            writer.WriteLine("Full Dataset:");
            writer.WriteLine(string.Join(", ", dataset));
            writer.WriteLine("\nFinal Calculations:");
            writer.WriteLine($"Max: {max}");
            writer.WriteLine($"Min: {min}");
            writer.WriteLine($"Average: {average}");
        }
    }
}