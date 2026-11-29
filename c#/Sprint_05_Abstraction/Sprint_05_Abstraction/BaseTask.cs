using System;
namespace Sprint_05_Abstraction
{
	public abstract class BaseTask
	{

		public int Id { get; private set; }
		public string Title { get; set; }

		protected BaseTask(int id, string title)
		{
			Id = id;
			Title = title;

		}

		public abstract string GetCategory();

		public void PrintSummary()
		{
			Console.WriteLine($"{GetCategory()} #{Id} {Title}");
		}
	}
}

