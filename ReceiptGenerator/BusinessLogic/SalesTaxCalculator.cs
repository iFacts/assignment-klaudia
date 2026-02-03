public static class SalesTaxCalculator
{
    public static Receipt Process(params Item[] receiptItems)
    {
        ItemSaleTaxCalculator itemSaleTax = new ItemSaleTaxCalculator();
        ReceiptFactory factory = new ReceiptFactory(itemSaleTax);
        var receipt = factory.CreateReceipt(receiptItems);

        return receipt;
    }

    public static void PrintReceipt(Receipt receipt) 
    { 
        foreach(var item in receipt.ReceiptItems)
        {
            Console.WriteLine($"{item.Quantity} {item.Name}: {item.PriceIncludingSalesTax}");
        }
        Console.WriteLine($"Sales Taxes: {receipt.SalesTax}");
        Console.WriteLine($"Total: {receipt.Total}");

    }
}

