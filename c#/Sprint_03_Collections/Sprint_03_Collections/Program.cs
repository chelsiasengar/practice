using System;

using System.Collections.Generic;

namespace Sprint_03_Collections
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<TaskItem> TaskList = new List<TaskItem>();
            TaskList.Add(new TaskItem(101, "review List<T> methods"));
            TaskList.Add(new TaskItem(102, "practice dictionary lookups"));
            TaskList.Add(new TaskItem(103, "push Sprint 3 in github"));

            Console.WriteLine($"Total tasks in list; {TaskList.Count}");
            foreach (TaskItem t in TaskList)
            {
                t.Print()
;           }

            Dictionary<int, TaskItem> taskLookup = new Dictionary<int, TaskItem>();
            foreach (TaskItem t in TaskList)
            {
                taskLookup.Add(t.Id, t);
            }

            int searchId = 102;
            if (taskLookup.TryGetValue(searchId, out TaskItem foundTask))
            {
                Console.WriteLine($"\nFound ID {searchId} instantly:");
                foundTask.MarkComplete();
                foundTask.Print();
            }
            else
            {
                Console.WriteLine($"Task {searchId} not found.");

            }

            TaskList.RemoveAt(0);
            Console.WriteLine($"\nRemaining tasks after Remove(0): { TaskList.Count}");

            Console.ReadLine();

        }
    }
}