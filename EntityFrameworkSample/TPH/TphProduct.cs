namespace EntityFrameworkSample.TPH;

public abstract class TphProduct
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
}

public class TphBook : TphProduct
{
    public string Author { get; set; } = null!;
    public int Pages { get; set; }
}

public class TphElectronic : TphProduct
{
    public string Brand { get; set; } = null!;
    public int WarrantyMonths { get; set; }
}
