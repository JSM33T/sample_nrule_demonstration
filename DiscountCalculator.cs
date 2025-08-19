namespace NRuleDemonstration
{
	public class DiscountCalculator
	{
		public decimal Calculate(Order o)
		{
			// base 5%
			decimal rate = 0.05m;

			if (o.Customer.IsPremium && o.Total > 1000)       // premium + big order
				rate = 0.20m;
			else if (o.Customer.IsPremium && o.HasCoupon)     // premium + coupon
				rate = 0.15m;
			else if (o.Total > 500)                           // large order
				rate = 0.10m;

			return o.Total * rate;
		}
	}
}
