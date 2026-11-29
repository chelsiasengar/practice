using System;

using System.Collections.Generic;

namespace Sprint_04_Inheritance
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            List<TaskItem> tasks = new List<TaskItem>
            {
                new TaskItem(1, "Read c# inheritance notes"),
                new urgentTask(2, "submit c# repo ", "tonight in github")
            };

            foreach (TaskItem t in tasks)
            {
                t.Print();
            }

            Console.ReadLine();

        }
    }
}