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
            Console.WriteLine("Базовые операции");
           SmartStack<int> stack1 = new SmartStack<int>();
            stack1.Push(1);
            stack1.Push(2);
            stack1.Push(3);

            Console.WriteLine("Стек после добавления 1,2,3:");
            foreach (var item in stack1)
            {
                Console.WriteLine(item + " "); 
            }
            
            Console.WriteLine($"Count = {stack1.Count}, Capacity = {stack1.Capacity}");

            Console.WriteLine($"Peek: {stack1.Peek()}");
            Console.WriteLine($"Pop: {stack1.Pop()}");
            Console.WriteLine($"Pop: {stack1.Pop()}");
            Console.WriteLine($"Count после 2 Pop {stack1.Count}");
            Console.WriteLine($"Capacity: {stack1.Capacity}");

            

            Console.WriteLine("Конструктор с коллекцией");
            List<int> list = new List<int> { 10, 20, 30, 40 };
            SmartStack<int> stack2 = new SmartStack<int>(list);
            Console.WriteLine("Исходная коллекция: 10, 20, 30, 40");
            foreach(var item in stack2)
            {
                Console.WriteLine(item + " ");

            }

            Console.WriteLine($"Count {stack2.Count}");

            Console.WriteLine("PushRange");

            SmartStack<int> stack3 = new SmartStack<int>();
            stack3.Push(100);
            stack3.Push(200);

            Console.WriteLine("Исходный стек: 200, 100");

            int[] newItems = { 1, 2, 3 };
            Console.WriteLine("Добавление 1, 2, 3");
            stack3.PushRange(newItems);

            Console.WriteLine("Результат:");

                foreach(var item in stack3)
            {
                Console.WriteLine(item + " ");
            }
            Console.WriteLine($"Count: {stack3.Count}");

            Console.WriteLine("Проверка Contains");

            Console.WriteLine($"Стек содержит 200? {stack3.Contains(200)}");
            Console.WriteLine($"Стек содержит 900? {stack3.Contains(900)}");


        }
    }
    
}
