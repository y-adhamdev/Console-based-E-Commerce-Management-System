namespace ECommers.Discount;
abstract class DiscountCalculator:IDiscount
{
    protected decimal _price;
    public DiscountCalculator(decimal price)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(price);
        _price = price;
    }
    public abstract decimal CalculateDiscount();
}

class RegularDiscount(decimal price) : DiscountCalculator(price)
{
    public override decimal CalculateDiscount()
    {
        return _price - (_price * 0.05m);
    }
}
class PremiumDiscount(decimal price ): DiscountCalculator(price)
{
    public override decimal CalculateDiscount()
    {
        return _price - (_price * 0.1m);
    }
}
class VIPDiscount(decimal price) : DiscountCalculator(price)
{
    public override decimal CalculateDiscount()
    {
        return _price - (_price * 0.2m);
    }
}
class StudentDiscount(decimal price) : DiscountCalculator(price)
{ 
    public override decimal CalculateDiscount()
    {
        return _price - (_price * 0.15m);
    }
}


