namespace ECommers.CartItem;
using ECommers.Product;

class CartItem
{
    private Product _product = null!;
    private int _quantity;
    public decimal Subtotal => Product.Price * Quantity;

    public CartItem(Product product, int quantity)
    {
        Product = product;
        Quantity = quantity;
    }

    public Product Product
    {
        get => _product;
        private set
        {
            _product = value ?? throw new ArgumentNullException(nameof(value), "Product cannot be empty");
        }
    }

    public int Quantity{
        get => _quantity;

        private set
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, _product.StockQuantity);
        _quantity = value;
        }
    }

    public void IncreaseQuantity(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        int newQuantity = checked(amount + _quantity);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(newQuantity, _product.StockQuantity);
        _quantity = newQuantity;
    }

    public void SetQuantity(int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(quantity, Product.StockQuantity);
        _quantity = quantity;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Name: {Product.Name}");
        Console.WriteLine($"Quantity: {Quantity}");
        Console.WriteLine($"Subtotal: {Subtotal}");
    }

}