using EntityFrameworkSample.ValueObjects;

namespace EntityFrameworkSample.Entities;

// Entity
public class Customer
{
    private Customer() { }  // برای EF
    public Customer(string fullName, Address shippingAddress)
    {
        FullName = fullName;
        ShippingAddress = shippingAddress;
    }

    public int Id { get; private set; }
    public string FullName { get; private set; }

    // Owned Type
    public Address ShippingAddress { get; private set; }

    public void ChangeAddress(Address newAddress) => ShippingAddress = newAddress;
}
