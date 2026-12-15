namespace ECommers.Product;
class Product
{
    private int _id;
    private string _name = string.Empty;
    private string _description = string.Empty;
    private decimal _price;
    private int _stockQuantity;
    private string _category = string.Empty;

    public void DisplayInfo()
    {
        Console.WriteLine($"ID: {Id}");
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Price: {Price}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Stock: {StockQuantity}");
        Console.WriteLine($"Category: {Category}");

    }

    internal void IncreaseStock(int amount)
    {
        if(amount <= 0)
        {
            throw new InvalidOperationException("Insufficient stock!");
        }
        StockQuantity += amount;
    }
    internal void DecreaseStock(int amount)
    {
         ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        if (amount > StockQuantity)
            throw new InvalidOperationException("Insufficient stock!");

        StockQuantity -= amount;
    }

    public Product(
        int id, string name, string description, decimal price, int stockQuantity, string category)
        {
            Id = id;
            Name = name;
            Description = description;
            Price = price;
            StockQuantity = stockQuantity;  
            Category = category;
        }

    public int Id
    {
        get => _id;
        private set
        {
            if(value <= 0)
            {
                throw new ArgumentException("Product ID must be greater than zero!");
            }
            _id = value;
        }
    }

    public string Name
    {
        get => _name;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Product name cannot be empty!");
            }
            _name = value.Trim();
        }
    }
    public string Description
    {
        get => _description;
        private set
        {
            _description = value.Trim();
        }
    }

    public decimal Price
    {
        get => _price;
        private set
        {
            if(value <= 0)
            {
                throw new ArgumentException("Product price must be greater than zero!");
            }
            _price = value;
        }
    }
    public int StockQuantity
    {
        get => _stockQuantity;
        private set
        {
            if(value < 0)
            {
                throw new ArgumentException("Stock quantity cannot be negative!");
            }
            _stockQuantity = value;
        }
    }
    public string Category
    {
        get => _category;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Product category cannot be empty!");
            }
            _category = value.Trim();
        }
    }
}