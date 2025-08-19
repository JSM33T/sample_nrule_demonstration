using NRuleDemonstration;

var samples = new[] {
	(Name: "Premium - big order", Order: new Order(new Customer(true), 1200m, false)),
	(Name: "Premium - has coupon", Order: new Order(new Customer(true), 200m, true)),
	(Name: "Non-premium - large order", Order: new Order(new Customer(false), 600m, false)),
	(Name: "Non-premium - small order", Order: new Order(new Customer(false), 80m, false)),
};

var traditional = new DiscountCalculator();
var simple = new SimpleRulesCalculator();
var nrules = new NRulesCalculator();

Console.WriteLine("=== Three Approaches Comparison ===\n");

foreach (var sample in samples)
{
	Console.WriteLine($"Scenario: {sample.Name}");
	Console.WriteLine($"Order: {sample.Order.Total:C}, Premium: {sample.Order.Customer.IsPremium}, Coupon: {sample.Order.HasCoupon}");

	var traditionalDiscount = traditional.Calculate(sample.Order);
	var simpleDiscount = simple.Calculate(sample.Order);
	var nrulesDiscount = nrules.Calculate(sample.Order);

	Console.WriteLine($"Traditional (if-else): {traditionalDiscount:C}");
	Console.WriteLine($"Simple Rules (LINQ):   {simpleDiscount:C}");
	Console.WriteLine($"NRules-style (Facts):  {nrulesDiscount:C}");
	Console.WriteLine(new string('-', 50));
}

Console.WriteLine("\n🎯 Summary:");
Console.WriteLine("• Traditional: Simple but becomes complex with more rules");
Console.WriteLine("• LINQ Rules: Clean and functional approach");
Console.WriteLine("• NRules-style: Good for complex rule interactions");
Console.WriteLine("\n💡 Choose based on complexity and maintainability needs!");
