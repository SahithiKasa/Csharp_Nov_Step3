using SynchronousCallsContainer;
using System;
using System.Threading;
using System.Xml.Schema;
class Program2
{
   public static void Main()
    {
        Console.WriteLine("Step 1: Start");
        // Synchronous call
        WorksCompleted.Works();
        Thread.Sleep(2000);
        Console.WriteLine("Step 3: End");
        
    }
    class CompletedWorks
    {


        public static void DoWork()
        {
            var workstartTime = DateTime.Now;
            Console.WriteLine("Step 2: Doing some work...");
            //Thread.Sleep(3000);
            // Simulating slow work
            for (int i = 1; i <= 5; i++)
            {

                Console.WriteLine("Working... " + i);
                Thread.Sleep(2000);   // 1-second delay
            }

            Console.WriteLine("Work Completed");

            var workendTime = DateTime.Now;
            var WorkelapsedTime = workstartTime - workendTime;
            Console.WriteLine($"Elapsed Time: {WorkelapsedTime.TotalSeconds} seconds");

        }

        public static void ReadingBook()
        {
            var ReadingstartTime = DateTime.Now;
            Thread.Sleep(6000);
            Console.WriteLine("Readng book Completed");
            var ReadingendTime = DateTime.Now;
            var ReadingelapsedTime = ReadingstartTime - ReadingendTime;

            Console.WriteLine($"Completed the Readingbook: {ReadingelapsedTime} ms.");
        }
    }


        class WorksCompleted
    {
        public static void Works()
        {
            /*****************For sequential order******************/
            Console.WriteLine("Sequential Works - Step By Step");
            var WorkStartTime = DateTime.Now;
            // Record start time for sequential process
            CompletedWorks.DoWork();
                CompletedWorks.ReadingBook();
            var WorkendTime = DateTime.Now;
            // 4 secs
            var sequentialElapsedTime = WorkendTime - WorkStartTime;
            Console.WriteLine($"Sequential downloading completed. Total elapsed time: {sequentialElapsedTime.TotalMilliseconds} ms.");



        }
    }


}



    
   

