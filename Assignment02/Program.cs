using System;
using System.Drawing;
using System.Net;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment02
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Q01
            //Console.Write("Enter a Number: ");
            //bool flage = int. TryParse(Console.ReadLine() , out int num);
            //while (!flage)
            //{
            //    Console.WriteLine("You must enter a number");
            //    flage = int.TryParse(Console.ReadLine() , out num);
            //}

            //Console.WriteLine($"Your number is {num}");
            #endregion

            #region Q02
            //Console.Write("Enter a number: ");

            //bool success = int.TryParse(Console.ReadLine(), out int result);

            //if (success)
            //{
            //    Console.WriteLine($"The Convert to int is Success {result}");
            //}
            //else
            //{
            //    Console.WriteLine("The Convert to int is not Success");
            //}
            ////The user Will enter the number 
            ////if the inbut is numer it Convert to int number
            ////else the massege is "The Convert to int is not Success"
            #endregion

            #region Q03
            //double num1 = 5.5;
            //double num2 = 2.2;

            //double result = num1 + num2;

            //Console.WriteLine($"result is: {result}");
            ////The type of num1 and num2 are a double 
            ////The result is add num2 to num1 5.5 + 2.2 = 7.7
            #endregion

            #region Q04
            //string String = "Hello Route ";

            //string sub = String.Substring(6, 5);

            //Console.WriteLine($"original: {String}");
            //Console.WriteLine($"Substring: {sub}");
            #endregion

            #region Q05
            //int a = 2;
            //int b = a;

            //Console.WriteLine($"A={a} B={b}");
            ////The variable b Will take the Value 2 of variable a
            ////the resulte is a=2 , b=2
            #endregion

            #region Q06
            //int[] arr01 = { 10, 20, 30, 40, 50, 60, };

            //int[] arr02 = arr01;// Copy the reference from arr1 to arr2 
            //arr02[0] = 100;// Modify the first element of  arr2

            //Console.WriteLine("arr1[0] = " + arr01[0]);
            //Console.WriteLine("arr2[0] = " + arr02[0]);

            ////int[] arr2 = arr1; The contents of the array are not copied, but the reference(address) is copied.
            ////arr1 and arr2 both point to the same array in memory.
            ////arr2 will affect arr1.
            #endregion

            #region Q07
            //string str01 = "Amr";
            //string str02 = " Hesham";
            //string res = str01 + str02;
            //Console.WriteLine(res);
            #endregion

            #region Q08
            //b) A value 1 will be assigned to d.
            #endregion

            #region Q09
            //a) 6.5 1
            #endregion

            #region Q10
            //d) 7 7
            #endregion

        }
    }
}
