//using System;
//namespace CallbyRefandValue_Prac
//{
//    class program1
//    {
//        static void Main()
//        {
//            int outSideVar;    //in out method we need not to initialize//

//            ModifyValue(out outSideVar);

//            Console.WriteLine(outSideVar);
//        }

//        static void ModifyValue(out int inSideVar)
//        {
//            inSideVar = 22;              //we have to initialize inside the method//
//
//       }

//}

//call by reference-ref

//using System;
//    namespace CallbyRef
//{


//    class program
//    {

//        static void Main()
//        {
//            int outSideVar = 90;   //in the ref we have to initialize the variable in starting //
//           ModifyValue(ref outSideVar);
//           Console.WriteLine(outSideVar);
//       }
//      static int  ModifyValue(ref int insideVar) {
//            //here we dont need to update the value we can use the value here also as 90//
//          return insideVar;
//      }
//  }
//}

using System;

class RefOutTogether
{
    static void ProcessMarks(ref int marks, out string grade)
    {
        // modify the incoming value
        marks = marks + 10;

        // assign grade (out must be assigned)
        if (marks >= 90)
            grade = "A";
        else if (marks >= 75)
            grade = "B";
        else
            grade = "C";
    }

    static void Main()
    {
        int studentMarks = 80;  // initialized for ref
        string studentGrade;    // uninitialized for out

        ProcessMarks(ref studentMarks, out studentGrade);

        Console.WriteLine("Final Marks: " + studentMarks);
        Console.WriteLine("Grade: " + studentGrade);
    }
}
