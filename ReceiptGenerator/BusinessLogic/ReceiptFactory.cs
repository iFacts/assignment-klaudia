public class ReceiptFactory
{
    public ItemSaleTaxCalculator SalesTaxRule {  get; set; }

    public ReceiptFactory(ItemSaleTaxCalculator taxRule)
    {
        SalesTaxRule = taxRule;
    }

    public Receipt CreateReceipt(Item[] items)
    {
        var receiptItems = items.Select(item =>
        {
            var saleTax = SalesTaxRule.CalculateTax(item);
            var priceIncludingTax = item.BasePrice + saleTax;
            return new ReceiptItem(item.Name, saleTax, priceIncludingTax);
        }).ToList();

        var receipt = new Receipt(receiptItems);

        return receipt;
    }
}

