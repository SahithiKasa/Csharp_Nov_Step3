using System;
using System.Threading;
class Program
{
   public static void Main()
    {
        Console.WriteLine("Step 1: Start");

        DoWork();   // Synchronous call

        Console.WriteLine("Step 3: End");
    }

    public static void DoWork()
    {
        Console.WriteLine("Step 2: Doing some work...");

        // Simulating slow work
        for (int i = 1; i <= 5; i++)
        {
          
            Console.WriteLine("Working... " + i);
          Thread.Sleep(1000);   // 1-second delay
        }

        Console.WriteLine("Work Completed");
    }
}
