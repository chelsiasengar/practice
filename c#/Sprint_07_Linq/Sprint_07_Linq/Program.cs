using System;
using System.Collections.Generic;
using System.Linq; // Required for Where, Select, OrderBy, FirstOrDefault, Count

namespace Sprint_07_Linq
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<TaskItem> tasks = new List<TaskItem>
            {
                new TaskItem(1, "Review OOP basics", 2, true),
                new TaskItem(2, "Practice LINQ queries", 1, false),
                new TaskItem(3, "Finish Sprint 8 File I/O", 1, false),
                new TaskItem(4, "Organize GitHub repo", 3, false)
            };

            // 1. WHERE + ORDERBY: Pending tasks sorted by Priority (1 = highest)
            var pendingSorted = tasks
                .Where(t => !t.IsDone)
                .OrderBy(t => t.Priority)
                .ToList();

            Console.WriteLine("=== Pending Tasks (By Priority) ===");
            foreach (var t in pendingSorted)
            {
                Console.WriteLine($"[P{t.Priority}] #{t.Id}: {t.Title}");
            }

            // 2. SELECT: Extract only the titles of pending tasks
            List<string> pendingTitles = tasks
                .Where(t => !t.IsDone)
                .Select(t => t.Title)
                .ToList();

            Console.WriteLine("\n=== Pending Titles Only ===");
            Console.WriteLine(string.Join(", ", pendingTitles));

            // 3. FIRSTORDEFAULT: Safe search returning null if not found
            TaskItem found = tasks.FirstOrDefault(t => t.Id == 3);
            TaskItem missing = tasks.FirstOrDefault(t => t.Id == 99);

            Console.WriteLine($"\nFound ID 3: {found?.Title ?? "None"}");
            Console.WriteLine($"Found ID 99: {missing?.Title ?? "Not Found (returned null safely)"}");

            // 4. AGGREGATION: Count & Any
            int completedCount = tasks.Count(t => t.IsDone);
            bool hasHighPriorityPending = tasks.Any(t => !t.IsDone && t.Priority == 1);

            Console.WriteLine($"\nCompleted count: {completedCount}");
            Console.WriteLine($"Any high-priority pending? {hasHighPriorityPending}");

            Console.ReadLine();
        }
    }
}