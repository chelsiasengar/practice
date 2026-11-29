using System;

namespace Sprint_05_Abstraction
{
    internal class Program
    {
        static void Main(string[] args)
        {
            WorkTask wt = new WorkTask(10, "Finalize C# exam prep", "University");
            wt.PrintSummary();
            wt.SendReminder();

            IRemindable reminderItem = wt;
            reminderItem.SendReminder();

            Console.ReadLine();
        }
    }
}
