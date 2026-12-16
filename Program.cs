using ECommers.Product;
using ECommers.ProductManagement;
using ECommers.User;
using ECommers.UserManage;
class Program
{
    static void Main()
    {
        ProductManager productManager = new();
        UserManager userManager = new();

        try
        {
            List<Product> products = [
                new Product(101, "iPhone 15", "Apple smartphone with 128GB storage.", 1500m, 5, "Smartphones"),
                new Product(102, "Samsung Galaxy S24", "Android smartphone with 256GB storage.", 1000m, 4, "Smartphones"),
                new Product(103, "Lenovo ThinkPad", "Business laptop with Intel Core i7 processor.", 1700m, 10, "LapTops"),
                new Product(104, "Logitech G102", "Gaming mouse with adjustable DPI.", 100m, 15, "Accessories"),
                new Product(105, "Nike Air Max", "Comfortable running shoes with lightweight cushioning technology.", 50m, 15, "Shoes")
                ];

            foreach(Product product in products)
            {
                productManager.AddProduct(product);
            }

            List<User> users = [
                new User(1, "Ali", "ali@gmail.com", "+998 55 555 55 55"),
                new User(2, "Vali", "vali@gmail.com", "+998 55 555 55 56"),
                new User(3, "Hasan", "hasan@gmail.com", "+998 55 555 55 57")
                ];

            



// ==============================================================


            // foreach(User user in users)
            // {
            //     userManager.AddUser(user);
            //     // user.DisplayInfo();
            // }

            // System.Console.WriteLine("=================");
            // userManager.GetUserById(1)!.DisplayInfo();
            // System.Console.WriteLine("=================");

            // System.Console.WriteLine(userManager.SearchUsers("ccc").Count);
            // System.Console.WriteLine("=================");
            // userManager.UserCount();
            // userManager.RemoveUser(2);
            // userManager.UserCount();
            // foreach(User user in userManager.GetAllUsers())
            // {
            //     user.DisplayInfo();
            // }
            // System.Console.WriteLine("======================");
            // foreach(Product product in productManager.GetAllProducts())
            // {
            //     product.DisplayInfo();
            // }

            // System.Console.WriteLine("========================");
            // System.Console.WriteLine(userManager.SearchUsers("San").Count);
            // System.Console.WriteLine(productManager.SearchProducts("lENovo").Count);


// ==============================================================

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


        }catch(ArgumentOutOfRangeException ex)
        {
            System.Console.WriteLine(ex.Message);
        }
        catch(InvalidOperationException ex)
        {
            System.Console.WriteLine(ex.Message);
        }catch(ArgumentException ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}