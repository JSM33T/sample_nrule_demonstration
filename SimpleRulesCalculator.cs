using System;
using System.Linq;

namespace NRuleDemonstration
{
	public record Customer(bool IsPremium);
	public record Order(Customer Customer, decimal Total, bool HasCoupon);

	public class SimpleRulesCalculator
	{
		private static readonly (Func<Order, bool> condition, decimal rate, string name)[] Rules = {
			(o => o.Customer.IsPremium && o.Total > 1000, 0.20m, "Premium Big Order"),
			(o => o.Customer.IsPremium && o.HasCoupon, 0.15m, "Premium Coupon"),
			(o => o.Total > 500, 0.10m, "Large Order"),
			(o => true, 0.05m, "Default") // fallback
        };

		public decimal Calculate(Order order)
		{
			var rule = Rules.First(r => r.condition(order));
			return order.Total * rule.rate;
		}
	}
}
