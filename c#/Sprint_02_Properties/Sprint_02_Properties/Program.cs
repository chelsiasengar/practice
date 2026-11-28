using System;

namespace Sprint_02_Properties;

internal class Program
{
    static void Main(string[] args)
    {
        TaskItem t1 = new TaskItem(1, "Master c# properties.");
        t1.Print();

        t1.Title = " ";
        t1.Print();

        t1.Title = "Master c# properties and encapsulation";
        t1.MarkComplete();
        t1.Print();


        Console.ReadLine();
    }
}

