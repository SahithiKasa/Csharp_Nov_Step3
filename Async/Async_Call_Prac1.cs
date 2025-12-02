using System;

using System.Threading.Tasks;

namespace Csharp_Nov_Step3
{
    class AsyncExample
    {
        static async Task Main()
        {
            Console.WriteLine("Main started.");
            await PrintMessageAsync();

            Console.WriteLine("Main ended.");
            

        }
        static async Task PrintMessageAsync()
        {
            Console.WriteLine("Task started.");

            await Task.Delay(4000);

            Console.WriteLine("Task Ended.");

        }

    }
}