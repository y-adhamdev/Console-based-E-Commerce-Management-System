namespace ECommers.ShoppingCard;
using ECommers.Product;
using ECommers.CartItem;
class ShoppingCart
{
    private readonly List<CartItem> _items = [];

    public void AddToCart(Product product, int quantity)
    {
        ArgumentNullException.ThrowIfNull(product);
        CartItem? product1 = _items.Find(cI => cI.Product.Id == product.Id);
       
        if(product1 == null)
        {
            CartItem cartItem = new(product, quantity);
            _items.Add(cartItem);
        }
        else
        {
            product1.IncreaseQuantity(quantity);
        }
    }

    public void RemoveFromCart(int productId)
    {
        CartItem? product1 = _items.Find(cI => cI.Product.Id == productId);
        if (product1 == null)
        {
            throw new InvalidOperationException("Product was not found in the cart.");
        }
        _items.Remove(product1);
    }

    public decimal GetTotalPrice()
    {
        decimal totalPrice = 0;
        foreach(CartItem item in _items)
        {
            totalPrice += item.Subtotal;
        }
        return totalPrice;
    }

    public List<CartItem> GetCartItems()
    {
        List<CartItem> copy = [.. _items];
        return copy;
    }

    public void ClearCart()
    {
        _items.Clear();
    }

    public void UpdateQuantity(int productId, int quantity)
    {
        CartItem? product1 = _items.Find(cI => cI.Product.Id == productId);
        ArgumentNullException.ThrowIfNull(product1);
        product1.SetQuantity(quantity);        
    }
    

    public void DisplayCart()
    {
        foreach(CartItem item in _items)
        {
            item.DisplayInfo();
        }
    }
}