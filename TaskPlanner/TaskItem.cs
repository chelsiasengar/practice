using System;
namespace TaskPlanner
{
	public class TaskItem
	{
		public int Id;
		public String Title;
		public bool Isdone;

		public TaskItem(int id,string title)
		{
			Id = id;
			Title = title;
			Isdone = false;

		}

		public void Print()
		{
            Console.WriteLine($"#{Id}: {Title} | Done: {Isdone}");

        }

    }
}

