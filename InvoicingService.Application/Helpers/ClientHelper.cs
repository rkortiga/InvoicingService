namespace InvoicingService.Application.Helpers
{
	public static class ClientHelper
	{
		public static void GuardName(string? name)
		{
			if (string.IsNullOrWhiteSpace(name))
			{
				throw new ArgumentException("Client name is required.", nameof(name));
			}
		}

		public static string? NormalizeEmail(string? email)
		{
			return email?.Trim();
		}

		public static string? NormalizePhone(string? phone)
		{
			return phone?.Trim();
		}
	}
}
