using System;

namespace CallbyValue
{
    class program
    {
        static void Main()
        {
            int outSideVar = 90;
            

            ModifyValue(outSideVar);   //Here this memory adress is different from the insidevar adresss//
            Console.WriteLine(outSideVar);
           
        }
        static int ModifyValue(int insideVar)
        {
            insideVar = 100;     //here we are modifying the value for insidevar but the value of outsidevar doesnt change
            return insideVar;
            
           
        }
    }             //here we also cant able to return the multiple values//
}    //so to avoid these prblms we can use call by ref and out//