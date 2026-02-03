public class Receipt
{
    public List<ReceiptItem> ReceiptItems { get; set; }
    public decimal SalesTax => Utils.RoundToTheNearest(ReceiptItems.Sum(item => item.SaleTax));
    public decimal Total => 
        Utils.RoundToTheNearest(ReceiptItems.Sum(item => item.Quantity * item.ExactPriceIncludingSalesTax));

    public Receipt(List<ReceiptItem> receiptItems)
    {
        ReceiptItems = receiptItems;
    }
}