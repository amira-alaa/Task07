using Microsoft.VisualBasic;
using Task07.Classes;
using Task07.Employee_Manager;

namespace Task07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01
            #region 1
            //Calculator sum = new Calculator();
            //int res1 = sum.Add(5, 10);
            //int res2 = sum.Add(5, 10, 15);
            //double res3 = sum.Add(5.2, 10.3);
            //Console.WriteLine($"Sum Of Two Integers = {res1}");
            //Console.WriteLine($"Sum Of Three Integers = {res2}");
            //Console.WriteLine($"Sum Of Two Double = {res3}");
            #endregion

            #region 2
            //Rectangle rec;

            //rec = new Rectangle();
            //Console.WriteLine(rec);

            //rec = new Rectangle(10, 5);
            //Console.WriteLine(rec);

            //rec = new Rectangle(5);
            //Console.WriteLine(rec);

            #endregion

            #region 3
            //Complex num1 = new Complex()
            //{
            //    Real = 10,
            //    Imaginary = 20
            //};
            //Complex num2 = new Complex()
            //{
            //    Real = 8,
            //    Imaginary = 15
            //};

            //Complex num3;
            //Console.WriteLine("Summation");

            //num3 = num1 + num2;
            //Console.WriteLine(num3);

            //Console.WriteLine("Subtraction");

            //num3 = num1 - num2;
            //Console.WriteLine(num3);
            #endregion

            #region 4
            //Employee employee = new Employee();
            //Console.WriteLine(employee.Work());

            //Manager manager = new Manager();
            //Console.WriteLine(manager.Work());
            #endregion

            #region 5
            //// it isn't Explained.
            //BaseClass Msg = new BaseClass();
            //Console.WriteLine(Msg.DisplayMessage());

            //DerivedClass2 message1 = new DerivedClass2();
            //Console.WriteLine(message1.DisplayMessage()); 

            //DerivedClass1 message2 = new DerivedClass1();
            //Console.WriteLine(message2.DisplayMessage());
            #endregion
            #endregion

            #region Part02

            //Duration D1;

            //D1 = new Duration(1, 10, 15);
            //Console.WriteLine($"D1 = {D1.ToString()}");
            //Console.WriteLine($"Hash Code Of D1 = {D1.GetHashCode()}");

            //D1 = new Duration(3600);
            //Console.WriteLine($"D1 = {D1.ToString()}");

            //Duration D2 = new Duration(7800);
            //Console.WriteLine($"D2 = {D2.ToString()}");
            //Console.WriteLine($"D1 {D1.Equals(D2)} Equal D2");

            //Duration D3 = new Duration(666);
            //Console.WriteLine($"D3 = {D3.ToString()}");

            
            //D3 = D1 + D2;
            //Console.WriteLine($"D1 + D2 = {D3.ToString()}");

            //D3 = D1 + new Duration(7800);
            //Console.WriteLine($"D1 + 7800 = {D3.ToString()}");

            //D3 = new Duration(666) + D3;
            //Console.WriteLine($"666 + D3 = {D3.ToString()}");

            //D3 = ++D1;
            //Console.WriteLine($"++D1 = {D3.ToString()}");

            //D3 = --D2;
            //Console.WriteLine($"--D2 = {D3.ToString()}");

            //D1 = D1 - D2;
            //Console.WriteLine($"D1 - D2 = {D1.ToString()}");

            //if (D1 > D2) Console.WriteLine("D1 > D2");
            //else Console.WriteLine("D1 < D2");

            //if (D1 <= D2) Console.WriteLine("D1 <= D2");
            //else Console.WriteLine("D1 > D2");

            //if (D1) Console.WriteLine($"D1 not Zero : {D1}");
            //else Console.WriteLine($"D1 is Zero : {D1}");

            //DateTime Obj = (DateTime)D1;
            //Console.WriteLine($"D1 as DateTime = {Obj}");
           
            #endregion
        }
    }
}
