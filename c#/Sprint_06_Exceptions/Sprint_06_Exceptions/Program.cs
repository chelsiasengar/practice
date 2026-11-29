using System;

namespace Sprint_06_Exceptions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TaskService service = new TaskService();

            string[,] testCases =
            {
                { "abc", "Study exceptions" },   // Triggers FormatException
                { "-5", "Negative ID task" },    // Triggers ArgumentOutOfRangeException
                { "10", "" },                    // Triggers custom InvalidTaskException
                { "20", "Complete Sprint 6" }
            };

            for (int i = 0;i < testCases.GetLength(0); i++)
            {
                Console.WriteLine($"\n--- Attempt {i + 1} ---");
                try
                {
                    service.AddTask(testCases[i, 0], testCases[i, 1]);
                }
                catch (FormatException ex)
                {
                    Console.WriteLine($"[Format Error] ID must be a number: {ex.Message}");
                }
                catch (InvalidTaskException ex)
                {
                    Console.WriteLine($"[Validation Error] {ex.Message}");
                }
                catch (Exception ex) // General catch-all MUST come last
                {
                    Console.WriteLine($"[General Error] {ex.GetType().Name}: {ex.Message}");
                }
                finally
                {
                    Console.WriteLine("Cleanup complete (finally block always runs).");
                }
            }

            Console.ReadLine();
        }
        }
    }
