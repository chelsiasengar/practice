using System;
namespace Sprint_06_Exceptions
{
	public class InvalidTaskException : Exception
	{
		public InvalidTaskException(string message) : base(message)
		{
		}
	}
}

