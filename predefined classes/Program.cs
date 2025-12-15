using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace predefined_classes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //STACK
            Stack<int> stack = new Stack<int>();
            stack.Push(10);
            stack.Push(20);
            stack.Pop();

            Console.WriteLine("Stack elements:");
            foreach (int item in stack)
            {
                Console.WriteLine(item);
            }

            //QUEUE
            Queue<int> queue = new Queue<int>();
            queue.Enqueue(5);
            queue.Enqueue(15);
            queue.Dequeue();

            Console.WriteLine("\nQueue elements:");
            foreach (int item in queue)
            {
                Console.WriteLine(item);
            }

            //LINKED LIST
            LinkedList<int> list = new LinkedList<int>();
            list.AddLast(100);
            list.AddLast(200);
            list.AddFirst(50);
            list.Remove(200);

            Console.WriteLine("\nLinked List elements:");
            foreach (int item in list)
            {
                Console.WriteLine(item);
            }
        }
    }
}
