using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aditya_ConsoleApp1
{
     interface Interface1
    {
         void Playing();
    }

    class ChildClass : Interface1
    {
        public void Playing()
        {
            Console.WriteLine("child is playing");
        }
    }

}
