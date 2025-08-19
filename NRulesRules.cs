using NRules.Fluent;

namespace NRuleDemonstration.Rules
{
	// NRules rule definitions using fluent API
	public class PremiumBigOrderRule : Rule
	{
		public override void Define()
		{
			Customer customer = null!;
			Order order = null!;

			When()
				.Match(() => customer, c => c.IsPremium)
				.Match(() => order, o => o.Customer == customer && o.Total > 1000);

			Then()
				.Do(ctx => ctx.Insert(new DiscountFact
				{
					Rate = 0.20m,
					Amount = order.Total * 0.20m,
					RuleName = "Premium Big Order (NRules)"
				}));
		}
	}

	public class PremiumCouponRule : Rule
	{
		public override void Define()
		{
			Customer customer = null!;
			Order order = null!;

			When()
				.Match(() => customer, c => c.IsPremium)
				.Match(() => order, o => o.Customer == customer && o.HasCoupon);

			Then()
				.Do(ctx => ctx.Insert(new DiscountFact
				{
					Rate = 0.15m,
					Amount = order.Total * 0.15m,
					RuleName = "Premium Coupon (NRules)"
				}));
		}
	}

	public class LargeOrderRule : Rule
	{
		public override void Define()
		{
			Order order = null!;

			When()
				.Match(() => order, o => o.Total > 500);

			Then()
				.Do(ctx => ctx.Insert(new DiscountFact
				{
					Rate = 0.10m,
					Amount = order.Total * 0.10m,
					RuleName = "Large Order (NRules)"
				}));
		}
	}

	public class DefaultDiscountRule : Rule
	{
		public override void Define()
		{
			Order order = null!;

			When()
				.Match(() => order)
				.Not<DiscountFact>();

			Then()
				.Do(ctx => ctx.Insert(new DiscountFact
				{
					Rate = 0.05m,
					Amount = order.Total * 0.05m,
					RuleName = "Default (NRules)"
				}));
		}
	}
}
