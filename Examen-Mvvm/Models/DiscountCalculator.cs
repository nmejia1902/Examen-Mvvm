namespace Examen_Mvvm.Models;

public static class DiscountCalculator
{
    public static decimal CalculateDiscountPercentage(decimal subtotal)
    {
        return subtotal switch
        {
            >= 1000 and < 5000 => 10m,
            >= 5000 and < 10000 => 20m,
            >= 10000 and < 20000 => 30m,
            _ => 0m
        };
    }

    public static decimal CalculateDiscountAmount(decimal subtotal, decimal discountPercentage)
    {
        return subtotal * (discountPercentage / 100m);
    }

    public static decimal CalculateTotal(decimal subtotal, decimal discountAmount)
    {
        return subtotal - discountAmount;
    }
}