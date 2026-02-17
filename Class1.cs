using System;
using System.Dynamic;

namespace Aditya_ConsoleApp1
{


    interface Vehical
    {
        void Play();
    }

    class Car : Vehical
    {
        void Play()
        {
            Console.WriteLine("runnug");
        }

        void Vehical.Play()
        {
            Play();
        }
    }

    public abstract class test
    {
        public virtual void Rest()
        {
            Console.WriteLine("HolaWorld");
        }   
    }
}
  