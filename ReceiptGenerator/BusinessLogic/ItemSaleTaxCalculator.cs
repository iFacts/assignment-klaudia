public class ItemSaleTaxCalculator : ITaxCalculator
{
    public decimal CalculateTax(Item item)
    {
        var saleTaxPercentage = 0m;
        saleTaxPercentage += !TaxOptions.SalesTaxExempt.Contains(item.Category) ? TaxOptions.SaleTaxRate : 0;
        saleTaxPercentage += item.IsImported ? TaxOptions.ImportTaxRate : 0;

        var saleTax = item.BasePrice * saleTaxPercentage;

        return saleTax;
    }
}
