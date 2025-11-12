using System;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Введите начало диапазона: ");
        int start = int.Parse(Console.ReadLine());

        Console.Write("Введите конец диапазона: ");
        int end = int.Parse(Console.ReadLine());

        Console.Write("Введите количество потоков: ");
        int threadCount = int.Parse(Console.ReadLine());

        Console.WriteLine($"\nЗапуск {threadCount} потоков для диапазона {start}-{end}...\n");

        Thread[] threads = new Thread[threadCount];
        int numbersPerThread = (end - start + 1) / threadCount;
        int remainder = (end - start + 1) % threadCount;

        int currentStart = start;

        for (int i = 0; i < threadCount; i++)
        {
            int threadStart = currentStart;
            int threadEnd = threadStart + numbersPerThread - 1;

            if (remainder > 0)
            {
                threadEnd++;
                remainder--;
            }

            if (i == threadCount - 1)
            {
                threadEnd = end;
            }

            int threadNumber = i + 1;

            threads[i] = new Thread(() => DisplayNumbers(threadStart, threadEnd, threadNumber));
            threads[i].Start();

            currentStart = threadEnd + 1;
        }

        foreach (Thread thread in threads)
        {
            thread.Join();
        }

        Console.WriteLine("\nВсе потоки завершили работу!");
    }

    static void DisplayNumbers(int start, int end, int threadNumber)
    {
        Console.WriteLine($"Поток {threadNumber} начал работу: числа от {start} до {end}");

        for (int i = start; i <= end; i++)
        {
            Console.WriteLine($"Поток {threadNumber}: {i}");
        }

        Console.WriteLine($"Поток {threadNumber} завершил работу");
    }
}