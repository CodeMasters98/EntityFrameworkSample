namespace EntityFrameworkSample.TPT;

public abstract class TptProduct
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
}

public class TptBook : TptProduct
{
    public string Author { get; set; } = null!;
    public int Pages { get; set; }
}

public class TptElectronic : TptProduct
{
    public string Brand { get; set; } = null!;
    public int WarrantyMonths { get; set; }
}