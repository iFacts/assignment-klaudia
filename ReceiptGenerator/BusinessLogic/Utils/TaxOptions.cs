public static class TaxOptions
{
    public const decimal SaleTaxRate = 0.15m;
    public const decimal ImportTaxRate = 0.10m;

    public static HashSet<Category> SalesTaxExempt { get; } = new()
    {
        Category.Food, Category.Magazines, Category.Electronics
    };

}

