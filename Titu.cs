using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aditya_ConsoleApp1
{
     class Titu
    {
        //test
        private string name;
        private int age;


        // Properties
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public int Age
        {
            get { return age; }
            set { age = value; }
        }


        public void ShowInfo()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}");
        }

        public void Run()
        {
            Console.WriteLine($"{name}running...");

        }

        public Titu(String Name, int Age){
            name = Name;
            age = Age;
        }


        private double balance;

        public double Balance
        {
            get { return balance; }
            set
            {
                if (value >= 0)
                    balance += value;
            }
        }


    }   

    abstract class Animal
    {
         
        public abstract void animalSound();
        
        public void sleep()
        {
            Console.WriteLine("sleping.....");
        }
    }

     
    class Pig : Animal
    {
        public override void animalSound()
        {
            // The body of animalSound() is provided here
            Console.WriteLine("The pig says: wee wee");
        }
    }

}
