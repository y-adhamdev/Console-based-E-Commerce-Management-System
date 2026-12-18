using ECommers.Product;
using ECommers.ProductManagement;
using ECommers.User;
using ECommers.UserManage;
using ECommers.ShoppingCard;
using ECommers.Payment;
using ECommers.Discount;

class Program
{
    static void Main()
    {
        ProductManager productManager = new();
        UserManager userManager = new();
        ShoppingCart shoppingCart = new();

        try
        {
                var product1 = new Product(101, "iPhone 15", "Apple smartphone with 128GB storage.", 1500m, 5, "Smartphones");
                var product2 = new Product(102, "Samsung Galaxy S24", "Android smartphone with 256GB storage.", 1000m, 4, "Smartphones");
                var product3 = new Product(103, "Lenovo ThinkPad", "Business laptop with Intel Core i7 processor.", 1700m, 10, "LapTops");
                var product4 = new Product(104, "Logitech G102", "Gaming mouse with adjustable DPI.", 100m, 15, "Accessories");
                var product5 = new Product(105, "Nike Air Max", "Comfortable running shoes with lightweight cushioning technology.", 50m, 15, "Shoes");
           
                var user1 = new User(1, "Ali", "ali@gmail.com", "+998 55 555 55 55");
                var user2 = new User(2, "Vali", "vali@gmail.com", "+998 55 555 55 56");
                var user3 = new User(3, "Hasan", "hasan@gmail.com", "+998 55 555 55 57");
            
            shoppingCart.AddToCart(product1, 2);
            shoppingCart.AddToCart(product2, 1);
            shoppingCart.AddToCart(product3, 2);
            shoppingCart.AddToCart(product2, 1);

            // IPaymentMethod pay1 = new CashPayment(1, 100_000, 100_000);
            // System.Console.WriteLine(pay1.Pay());
            // System.Console.WriteLine(pay1.GetPaymentDetails());
            // System.Console.WriteLine(pay1.Pay());
            // System.Console.WriteLine(pay1.GetPaymentDetails());

            

            // IPaymentMethod pay2 = new CardPayment(2, 10_000, " 1224565789832412 ","Aliyev Vali");
            // System.Console.WriteLine(pay2.Pay());
            // System.Console.WriteLine(pay2.GetPaymentDetails());
            // System.Console.WriteLine(pay2.Pay());
            // System.Console.WriteLine(pay2.GetPaymentDetails());
            
            // Discount - test

            var calculator = new DiscountCalculator();

            IDiscount regular = new RegularDiscount(100_000m);
            IDiscount premium = new PremiumDiscount(100_000m);
            IDiscount vip = new VIPDiscount(100_000m);

            Console.WriteLine($"Result: {calculator.Calculate(regular)}");
            Console.WriteLine(calculator.Calculate(premium));
            Console.WriteLine(calculator.Calculate(vip));



// ==============================================================

            // // Console.WriteLine("====================");
            // shoppingCart.UpdateQuantity(102, 3);
            // // shoppingCart.AddToCart(product4, 30); 
            // // shoppingCart.RemoveFromCart(102);
            // // System.Console.WriteLine("Total: " + shoppingCart.GetTotalPrice());
            // shoppingCart.ClearCart();
            // shoppingCart.DisplayCart();

// ==============================================================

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