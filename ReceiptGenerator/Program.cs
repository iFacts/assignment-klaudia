Console.WriteLine("Receipt Generator");

var receiptDetails = SalesTaxCalculator.Process(
                new Item("Magazine", 10.49m, Category.Magazines),
                new Item("Shirt", 34.99m),
                new Item("Package of milk", 0.85m, Category.Food));

SalesTaxCalculator.PrintReceipt(receiptDetails);

Console.WriteLine(Console.ReadLine());