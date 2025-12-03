using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // 6. INVALID OPERATION
            List<int> nums = new List<int>();
            var item = nums[0];              // ❌ InvalidOperationException
            // 1. DivideByZeroException
            int a = 10;
            int b = 0;
            int result = a / b;   // Causes DivideByZeroException
            Console.WriteLine(result);

            // 2. FormatException
            int number = int.Parse("ABC");  // Cannot convert string to int

            // 3. IndexOutOfRangeException
            int[] arr = { 1, 2, 3 };
            Console.WriteLine(arr[5]);      // Wrong index

            // 4. NullReferenceException
            string text = null;
            Console.WriteLine(text.Length);  // Accessing null

            // 5. FileNotFoundException
            string data = File.ReadAllText("xyz.txt"); // File doesn't exist

            // 6. OverflowException
            checked
            {
                int big = int.MaxValue;
                big++;     // Causes OverflowException
            }
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine("❌ Invalid operation!");
            Console.WriteLine(ex.Message);
        }


        catch (DivideByZeroException ex)
        {
            Console.WriteLine("Error: You tried dividing a number by zero.");
        }
        catch (FormatException ex)
        {
            Console.WriteLine("Error: Invalid number format.");
        }
        catch (IndexOutOfRangeException ex)
        {
            Console.WriteLine("Error: You accessed an invalid array index.");
        }
        catch (NullReferenceException ex)
        {
            Console.WriteLine("Error: You tried using a null object.");
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine("Error: The file you are trying to read does not exist.");
        }
        catch (OverflowException ex)
        {
            Console.WriteLine("Error: Number overflow happened.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("General Error: " + ex.Message);
        }
        finally
        {
            Console.WriteLine("Finally block executed.");
        }
    }
}
 
