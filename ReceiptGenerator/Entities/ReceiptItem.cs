public class ReceiptItem
{
    public string Name { get; set; }
    public int Quantity { get; set; } = 1;
    public decimal SaleTax { get; set; }
    public decimal PriceIncludingSalesTax { get; set; }
    internal decimal ExactPriceIncludingSalesTax { get; set; }

    public ReceiptItem(string name, decimal saleTax, decimal priceIncludingSalesTax)
    {
        Name = name;
        SaleTax = saleTax;
        ExactPriceIncludingSalesTax = priceIncludingSalesTax;
        PriceIncludingSalesTax = Utils.RoundToTheNearest(priceIncludingSalesTax);
    }
}   