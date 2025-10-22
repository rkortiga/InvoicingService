namespace InvoicingService.Application.Helpers
{
	public static class SkuHelper
	{
		public static string NormalizeSku(string sku)
		{
			return sku?.Trim().ToUpperInvariant() ?? string.Empty;
		}

		public static void GuardName(string? name)
		{
			if (string.IsNullOrWhiteSpace(name))
			{
				throw new ArgumentException("Product name is required.", nameof(name));
			}
		}

		public static void GuardSku(string sku)
		{
			if (string.IsNullOrWhiteSpace(sku))
			{
				throw new ArgumentException("SKU is required.", nameof(sku));
			}
			if (sku.Length > 64)
			{
				throw new ArgumentException("SKU length must be ≤ 64.", nameof(sku));
			}
		}

		public static void GuardPrice(decimal price)
		{
			if (price < 0) throw new ArgumentException("Price cannot be negative.", nameof(price));
		}
	}
}
