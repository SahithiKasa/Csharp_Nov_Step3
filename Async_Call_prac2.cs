using System;

using System.Threading.Tasks;

namespace Csharp_Nov_Step3
{
    class AsyncWaitExample
    {
        static async Task Main()
        {

          
            Console.WriteLine("Program Started.");
           
            Console.WriteLine("Calling async method using await.\n");
            
            await LongRunningOperationAsync();

            Console.WriteLine("Returned after await.\n");
            Console.WriteLine("Calling async method using wait() blocking");
            
            Task task = LongRunningOperationAsync();
            task.Wait();

            Console.WriteLine("Returned after Task.Wait().\n");
            Console.WriteLine("Program Ended.");
        }

        static async Task LongRunningOperationAsync()
        {
            Console.WriteLine("Operation started....");

            await Task.Delay(4000);
            Console.WriteLine("Operation Ended.");
        }
    }
}