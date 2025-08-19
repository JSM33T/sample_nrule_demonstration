# NRule Demo - Traditional vs Rules Engine Approach

This .NET 8.0 console application demonstrates the difference between traditional imperative programming and a rules engine approach for calculating discounts.

## Project Structure

- **`DiscountCalculator.cs`** - Traditional imperative approach using if-else logic
- **`DiscountCalculatorNrules.cs`** - Rules engine approach with separate rule classes
- **`Program.cs`** - Main program that compares both approaches
- **`NRule.csproj`** - .NET 8.0 project file

## Business Rules

The discount calculation follows these rules (in priority order):

1. **Premium Big Order (20%)** - Premium customer with order > $1000
2. **Premium Coupon (15%)** - Premium customer with coupon
3. **Large Order (10%)** - Any order > $500
4. **Default (5%)** - Base discount for all other orders

## Approaches Compared

### Traditional Approach (`DiscountCalculator`)
- Uses nested if-else statements
- All logic in a single method
- Harder to maintain and extend
- Business rules mixed with implementation

### Rules Engine Approach (`RulesDiscountService`)
- Each rule is a separate class implementing `IDiscountRule`
- Rules have priorities and can be easily reordered
- Easy to add/remove/modify individual rules
- Clear separation of concerns
- More testable (each rule can be unit tested individually)

## Running the Application

```bash
dotnet run
```

## Key Benefits of Rules Engine Approach

1. **Maintainability** - Rules are isolated and can be modified independently
2. **Extensibility** - New rules can be added without changing existing code
3. **Testability** - Each rule can be unit tested in isolation
4. **Readability** - Business logic is more clearly expressed
5. **Flexibility** - Rules can be prioritized and conditionally applied

## Sample Output

The application tests both approaches with various scenarios and confirms they produce identical results, demonstrating that the rules engine approach maintains the same business logic while providing better code organization.

## Technologies Used

- .NET 8.0
- C# Records for immutable data structures
- LINQ for rule evaluation
- Console application for demonstration
