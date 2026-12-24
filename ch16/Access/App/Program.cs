using Shop;

Product product = new Product { Name = "Kettle" };
product.stock = 5;                                  // CS1061: internal members of another assembly are invisible
product.sku = "K-1";                                // CS0122: protected internal, and Program is not derived

class DiscountProduct : Product                     // derived, in ANOTHER assembly
{
    public void Prepare()
    {
        cost = 2.50m;                               // protected: fine
        sku = "DSC-01";                             // protected internal: fine through "protected"
        reorderLevel = 5;                           // private protected: needs the same assembly as well
        stock = 0;                                  // internal: invisible here too
    }
}
