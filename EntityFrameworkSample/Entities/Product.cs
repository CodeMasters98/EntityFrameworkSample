namespace EntityFrameworkSample.Entities;

public class Product
{
    public int Id { get; private set; }
    public string Name { get; private set; } = null!;
    public decimal Price { get; private set; }

    public Category Category { get; set; }
    public int CategoryId { get; set; }

    // Navigation for the split part
    public ProductDetail? Detail { get; private set; }

    private Product() { } // EF
    public Product(string name, decimal price, ProductDetail? detail = null)
    {
        Name = name;
        Price = price;
        Detail = detail;
    }

    public void SetDetail(ProductDetail detail) => Detail = detail;
}

public class ProductDetail
{
    // IMPORTANT: PK == FK to Product.Id
    public int Id { get; private set; }

    public string? Description { get; private set; }
    public decimal? WeightKg { get; private set; }
    public string? Dimensions { get; private set; }

    // Back reference (optional but useful)
    public Product Product { get; private set; } = null!;

    private ProductDetail() { } // EF
    public ProductDetail(string? description, decimal? weightKg, string? dimensions)
    {
        Description = description;
        WeightKg = weightKg;
        Dimensions = dimensions;
    }
}
