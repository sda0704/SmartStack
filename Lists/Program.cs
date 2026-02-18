using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Lists
{
    internal class Program
    {
        static void Main(string[] args)
        {

           SmartStack<int> stack1 = new SmartStack<int>();

            stack1.Push(1);
            stack1.Push(2);
            stack1.Push(3);

            foreach (var item in stack1)
            {
             Console.Write(item);
            }


        }
    }
    
}
