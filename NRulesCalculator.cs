using System;
using System.Collections.Generic;
using System.Linq;

namespace NRuleDemonstration
{
	// Simplified demonstration of NRules concepts 
	// (Real NRules 1.0.3 API is too old and problematic for .NET 8)
	public class NRulesCalculator
	{
		private readonly SimpleRuleEngine _engine;

		public NRulesCalculator()
		{
			_engine = new SimpleRuleEngine();

			// Add rules that demonstrate NRules-style concepts:
			// - Working Memory (facts)
			// - Rule priorities  
			// - Condition/Action patterns
			_engine.AddRule(new NRule
			{
				Name = "Premium Big Order",
				Priority = 1,
				When = (facts) => facts.Get<Customer>().IsPremium && facts.Get<Order>().Total > 1000,
				Then = (facts) => facts.Insert(new DiscountFact(0.20m, "Premium Big Order (NRules-style)"))
			});

			_engine.AddRule(new NRule
			{
				Name = "Premium Coupon",
				Priority = 2,
				When = (facts) => facts.Get<Customer>().IsPremium && facts.Get<Order>().HasCoupon,
				Then = (facts) => facts.Insert(new DiscountFact(0.15m, "Premium Coupon (NRules-style)"))
			});

			_engine.AddRule(new NRule
			{
				Name = "Large Order",
				Priority = 3,
				When = (facts) => facts.Get<Order>().Total > 500,
				Then = (facts) => facts.Insert(new DiscountFact(0.10m, "Large Order (NRules-style)"))
			});

			_engine.AddRule(new NRule
			{
				Name = "Default",
				Priority = 999,
				When = (facts) => true,
				Then = (facts) => facts.Insert(new DiscountFact(0.05m, "Default (NRules-style)"))
			});
		}

		public decimal Calculate(Order order)
		{
			// Create working memory and insert facts
			var workingMemory = new WorkingMemory();
			workingMemory.Insert(order);
			workingMemory.Insert(order.Customer);

			// Fire rules
			_engine.Fire(workingMemory);

			// Get best discount
			var discount = workingMemory.Get<DiscountFact>();
			return order.Total * discount.Rate;
		}
	}

	// NRules-style concepts
	public class SimpleRuleEngine
	{
		private readonly List<NRule> _rules = new();

		public void AddRule(NRule rule) => _rules.Add(rule);

		public void Fire(WorkingMemory memory)
		{
			var applicableRule = _rules
				.Where(r => r.When(memory))
				.OrderBy(r => r.Priority)
				.FirstOrDefault();

			applicableRule?.Then(memory);
		}
	}

	public class NRule
	{
		public string Name { get; set; } = "";
		public int Priority { get; set; }
		public Func<WorkingMemory, bool> When { get; set; } = null!;
		public Action<WorkingMemory> Then { get; set; } = null!;
	}

	public class WorkingMemory
	{
		private readonly List<object> _facts = new();

		public void Insert(object fact) => _facts.Add(fact);
		public T Get<T>() => _facts.OfType<T>().FirstOrDefault()!;
	}

	public record DiscountFact(decimal Rate, string RuleName);
}
