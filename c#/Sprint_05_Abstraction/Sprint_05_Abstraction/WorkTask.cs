using System;
namespace Sprint_05_Abstraction
{
	public class WorkTask : BaseTask, IRemindable
	{
		public string ClientName { get; set; }

		public WorkTask(int id, string title, string clientname) :base(id, title)
		{
			ClientName = clientname;
		}

		public override string GetCategory()
		{
			return $"WORK ({ClientName})";
		}

		public void SendReminder()
		{
            Console.WriteLine($"Reminder sent for WorkTask #{Id}: '{Title}' for {ClientName}.");
        }
	}
}

