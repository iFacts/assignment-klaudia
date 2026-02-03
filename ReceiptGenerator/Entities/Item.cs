public class Item
{
    public string Name { get; set; }
    public decimal BasePrice { get; set; }
    public Category Category { get; set; }
    public bool IsImported { get; set; }

    #region Constructors
    public Item(string name, decimal price, Category category = Category.Others, bool isImported = false)
    {
        Name = name;
        Category = category;
        BasePrice = price;
        IsImported = isImported;
    }

    public Item(string name, decimal price, bool isImported)
        : this(name, price, Category.Others, isImported) { }
    #endregion
}
