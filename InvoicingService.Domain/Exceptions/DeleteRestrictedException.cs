namespace InvoicingService.Domain.Exceptions
{
	public class DeleteRestrictedException : Exception
	{
		public DeleteRestrictedException()
		{
		}

		public DeleteRestrictedException(string message) : base(message)
		{
		}

		public DeleteRestrictedException(string message, Exception innerException) : base(message, innerException)
		{
		}
	}
}
