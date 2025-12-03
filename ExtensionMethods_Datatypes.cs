using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;


//"Hello world" -- 2

//"Hello world Hello world" -- 4

namespace ExtensitonMethodsNamepsaceDatatypes
{

    public static class StringExtensions
    {
        public static int WordCount(this string input)
        {

            //Hello world

            string[] words = input.Split(' ');   //["Hello" , "World"]
            int wordsLength = words.Length;
            return wordsLength;   //["Hello" , "World"]

            // Console.WriteLine(words.Length);
        }

    }


    class Program
    {
        static void Main()
        {
            string sentence = "Hello world";
            int wordsCount = sentence.WordCount();

            // Displaying the result
            Console.WriteLine($"Word count: {wordsCount}");








            string str3 = "Hello,World";
            string str2 = "Good,Morning";

            // Split and combine using Concat
            string[] finalArray = str3.Split(',')
                                      .Concat(str2.Split(','))
                                      .ToArray();

             //Print final array
            foreach (var item in finalArray)
            {
                Console.WriteLine(item);
            }
        }
    }
}



        
    
