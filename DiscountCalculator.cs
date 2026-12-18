class DiscountCalculator()
{
    public decimal Calculate(IDiscount discount)
    {
        return  discount.CalculateDiscount();
    }   
}


