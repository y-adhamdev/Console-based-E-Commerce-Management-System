namespace ECommers.ProductManagement;
using ECommers.Product;
class ProductManager
{
    private readonly List<Product> _products = [];
    public bool AddProduct(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);
        if(!_products.Exists(p => p.Id == product.Id))
        {
            _products.Add(product);
            return true;
        }
        throw new InvalidOperationException("This product ID has already in the list!");
    }

    public bool RemoveProduct(int id)
    {
        Product? product = _products.Find(p => p.Id == id);
        if(product != null)
        {
            _products.Remove(product);
            return true;
        }
        else
        {
            throw new InvalidOperationException("ID was not found!");
        }
    }

    public Product? GetProductById(int id)
    {
        Product? product = _products.Find(p => p.Id == id);
        return product;
    }

    public List<Product> GetAllProducts()
    {
        List<Product> copy = new List<Product>(_products);
        return copy;
    }

    public List<Product> SearchProducts(string keyword)
    {
        List<Product> result = _products.FindAll(p => p.Name.Contains(keyword, StringComparison.InvariantCultureIgnoreCase));
        return result;
    }
    public bool IncreaseStock(int id, int quantity)
    {
        Product? product = _products.Find(p => p.Id == id);
        if(product != null)
        {
            product.IncreaseStock(quantity);
            return true;
        }
         throw new InvalidOperationException("Product was not found!");;
    }

    public bool DecreaseStock(int id, int quantity)
    {
        Product? product = _products.Find(p => p.Id == id);
        if(product != null)
        {
            product.DecreaseStock(quantity);
            return true;
        }
         throw new InvalidOperationException("Product was not found!");;
    }
}