using System;
using System.Collections.Generic;
using System.IO;              // Required for File, StreamWriter, StreamReader
using System.Text.Json;       // Required for JsonSerializer

namespace Sprint_08_FileIO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<TaskItem> tasks = new List<TaskItem>
            {
                new TaskItem(1, "Complete all 8 C# sprints", true),
                new TaskItem(2, "Review notes.txt before exam", false)
            };

            // 1. JSON SERIALIZATION (Object List -> JSON string -> File)
            string jsonPath = "tasks.json";
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(tasks, options);

            File.WriteAllText(jsonPath, jsonString);
            Console.WriteLine("=== Saved tasks.json ===");
            Console.WriteLine(jsonString);

            // 2. JSON DESERIALIZATION (File -> JSON string -> Object List)
            if (File.Exists(jsonPath))
            {
                string loadedJson = File.ReadAllText(jsonPath);
                List<TaskItem> loadedTasks = JsonSerializer.Deserialize<List<TaskItem>>(loadedJson);

                Console.WriteLine("\n=== Loaded from tasks.json ===");
                foreach (var t in loadedTasks)
                {
                    Console.WriteLine($"[{t.Id}] {t.Title} - Done: {t.IsDone}");
                }
            }

            // 3. STREAMWRITER & STREAMREADER WITH 'using' (Plain Text Log)
            string logPath = "exam_log.txt";
            using (StreamWriter writer = new StreamWriter(logPath))
            {
                writer.WriteLine("C# Sprint 8 completed successfully.");
                writer.WriteLine($"Total tasks saved: {tasks.Count}");
            } // writer.Dispose() is called automatically here

            Console.WriteLine("\n=== Reading exam_log.txt ===");
            using (StreamReader reader = new StreamReader(logPath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    Console.WriteLine(line);
                }
            }

            Console.ReadLine();
        }
    }
}