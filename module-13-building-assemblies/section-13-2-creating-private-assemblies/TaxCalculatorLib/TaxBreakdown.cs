namespace TaxCalculatorLib;

public record TaxBreakdown(
    string StateCode,
    decimal Subtotal,
    decimal TaxRate,
    decimal TaxAmount,
    decimal Total);
