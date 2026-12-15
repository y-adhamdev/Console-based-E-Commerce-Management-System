using ECommers.Product;
using ECommers.ProductManagement;

class Program
{
    static void Main()
    {
        ProductManager productManager = new();

        try
        {
            var product1 = new Product(101, "iPhone 15", "Apple smartphone with 128GB storage.", 1500m, 5, "Smartphones");
            var product2 = new Product(102, "Samsung Galaxy S24", "Android smartphone with 256GB storage.", 1000m, 4, "Smartphones");
            var product3 = new Product(103, "Lenovo ThinkPad", "Business laptop with Intel Core i7 processor.", 1700m, 10, "LapTops");
            var product4 = new Product(104, "Logitech G102", "Gaming mouse with adjustable DPI.", 100m, 15, "Accessories");
            var product5 = new Product(105, "Nike Air Max", "Comfortable running shoes with lightweight cushioning technology.", 50m, 15, "Shoes");
            
            productManager.AddProduct(product1);
            productManager.AddProduct(product2);
            productManager.AddProduct(product3);
            productManager.AddProduct(product4);
            productManager.AddProduct(product5);


            // List<Product> result = productManager.GetAllProducts();
            // foreach(Product product in result)
            // {
            //     Console.WriteLine(product.Name);
            //     Console.WriteLine(product.StockQuantity);
            // }
            // System.Console.WriteLine(productManager.GetProductById(101));
            // List<Product>? result = productManager.SearchProducts("555");
           
           
            // List<Product> result2 = productManager.GetAllProducts();
            // productManager.UpdateStock(101, 20);
            // foreach(Product product in result2)
            // {
            //     Console.WriteLine(product.Name);
            //     Console.WriteLine(product.StockQuantity);
            // }

            // System.Console.WriteLine(productManager.RemoveProduct(101));


        }catch(InvalidOperationException ex)
        {
            System.Console.WriteLine(ex.Message);
        }catch(ArgumentException ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}