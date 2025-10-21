namespace InvoicingService.Application.Helpers
{
	public static class AbnValidator
	{
		private static readonly int[] Weights = [10, 1, 3, 5, 7, 9, 11, 13, 15, 17, 19];

		public static bool IsValid(string? abn)
		{
			if (string.IsNullOrWhiteSpace(abn)) return false;

			var digits = new string(abn.Where(char.IsDigit).ToArray());
			if (digits.Length != 11) return false;

			var first = digits[0] - '0' - 1;
			if (first < 0) return false;

			var sum = first * Weights[0];
			for (var i = 1; i < 11; i++)
			{
				var d = digits[i] - '0';
				if (d < 0 || d > 9) return false;
				sum += d * Weights[i];
			}

			return sum % 89 == 0;
		}

		public static string NormalizeAbn(string abn)
		{
			return new string((abn ?? string.Empty).Where(char.IsDigit).ToArray());
		}
	}
}
