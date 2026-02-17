using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aditya_ConsoleApp1
{
    internal class Program


    {

        
        public virtual void Working()
        {
            Console.WriteLine("working...");
        }

        public  int Sum(int a , int b)
        {
            return a + b;
        }

        public  float Sum(float a , float b)
        {
            return (float)(a + b);
        }
        static void Main(string[] args)
        {
            
            string[] cars = new string[4];



            //Console.WriteLine("enter name of cars");
            //for (int i = 0; i < cars.Length; i++)
            //{
            //    cars[i] = Console.ReadLine();
            //} 

            //foreach(string car in cars)
            //{   
            //    Console.WriteLine(car);
            //}

            //Array.Reverse(cars);  it will change the original array

            // we can also do using linq ,  var reversed = cars.Reverse();

            //foreach (string car in cars) { 
            //    Console.WriteLine(car);
            //}

            // Array.Sort()



            List<int> number = new List<int>();

            number.Add(1);
            number.Add(2);
            number.Add(3);

           //  Console.WriteLine(number.Count());

            //number.Remove(3);
            //foreach (int i in number) { 
            //    Console.WriteLine(i);
            //}
            //number.RemoveAt(0);
             
            bool iscontain = number.Contains(5);
           // Console.WriteLine(iscontain);
            //number.Count();


            //List<string> carList = cars.ToList();
            //carList.Add("Ford");
            //foreach (string i in carList) { 
            //    Console.WriteLine(i);
            //}



            //Dictionary<int, string> students = new Dictionary<int, string>();

            //students.Add(1, "John");    
            //students.Add(2, "Sarah");

            //Console.WriteLine(students[1]);  



            // titu file

            Titu t1 = new Titu("dev" , 20);
            //t1.Name = "aditya";
            //t1.Age = 3;
            // Console.WriteLine(t1.Name);
            // t1.ShowInfo();
            // t1.Run();

            t1.Balance = 444;
            // Console.WriteLine(t1.Balance);



             // child class object

            Child child = new Child();
            // child.Working();

            // over loading

            Program p1  = new Program();
            int output = p1.Sum(4,5);
            // Console.WriteLine(output);


            Pig pig = new Pig();
           // pig.animalSound();


            // interface

            ChildClass c1 = new ChildClass();
            // c1.Playing();


            Car car = new Car();

            //test2 tt1 = new test2();
            //tt1.Rest();


            // Null-Coalescing Operator     
            int? age = int.Parse(Console.ReadLine());
            int result = age ?? 18;
            Console.WriteLine($"result is {result}");



        }
    }

    class Child : Program
    {
        public string Model = "Unknown";

        public override void Working() {
            Console.WriteLine("child is working");
        }
    }
}
