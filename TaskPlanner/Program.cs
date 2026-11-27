using System;

namespace TaskPlanner
{
    class Program
    {
        static void Main()
        {
            TaskItem t1 = new TaskItem(1, "Study c# classes");
            t1.Print();

            Console.ReadLine();
        }
    }
}