using EntityFrameworkSample.Data;
using EntityFrameworkSample.Entities;
using EntityFrameworkSample.ValueObjects;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EntityFrameworkSample.Controllers;

[ApiController]
[Route("[controller]")]
public class CustomerController : ControllerBase
{
    private readonly ShopDbContext _dbContext;
    public CustomerController(ShopDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpPost]
    public async Task<IActionResult> Add()
    {

        var product = _dbContext.Products.Include(x => x.Category)
            .FirstOrDefault();

        // ساخت نمونه
        var customer = new Customer(
            fullName: "Ali Rezaei",
            shippingAddress: new Address("IR", "Tehran", "Valiasr St", "12345")
        );

        _dbContext.Customers.Add(customer);
        await _dbContext.SaveChangesAsync();

        // به‌روزرسانی Address
        customer.ChangeAddress(new Address("IR", "Shiraz", "Zand St", "98765"));
        await _dbContext.SaveChangesAsync();

        // کوئری روی فیلدهای Owned
        var tehranCustomers = await _dbContext.Customers
            .Where(c => c.ShippingAddress.City == "Tehran")
            .ToListAsync();

        return Ok();
    }
}
