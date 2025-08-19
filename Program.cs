using NRuleDemonstration;

var samples = new[] {
	(Name: "Premium - big order", Order: new Order(new Customer(true), 1200m, false)),
	(Name: "Premium - has coupon", Order: new Order(new Customer(true), 200m, true)),
	(Name: "Non-premium - large order", Order: new Order(new Customer(false), 600m, false)),
	(Name: "Non-premium - small order", Order: new Order(new Customer(false), 80m, false)),
};

var traditional = new DiscountCalculator();
var simple = new SimpleRulesCalculator();

Console.WriteLine("=== Traditional vs Simple Rules Comparison ===\n");

foreach (var sample in samples)
{
	Console.WriteLine($"Scenario: {sample.Name}");
	Console.WriteLine($"Order: {sample.Order.Total:C}, Premium: {sample.Order.Customer.IsPremium}, Coupon: {sample.Order.HasCoupon}");

	var traditionalDiscount = traditional.Calculate(sample.Order);
	var simpleDiscount = simple.Calculate(sample.Order);

	Console.WriteLine($"Traditional: {traditionalDiscount:C} | Simple Rules: {simpleDiscount:C}");
	Console.WriteLine(new string('-', 40));
}

Console.WriteLine("\n💡 Key Takeaway:");
Console.WriteLine("Sometimes simple is better than over-engineered!");
