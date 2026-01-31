using ASP.NET_02_Scoped.Models;

namespace ASP.NET_02_Scoped.Data;

public interface IProductReporository
{
    public Product AddProduct(Product product);
    public IEnumerable<Product> GetProducts();
}
