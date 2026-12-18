namespace ECommers.Payment;
abstract class Payment
{
    public int  Id {get; private set;}
    public decimal Amount {get; protected set;}
    public DateTime PaymentDate{get; private set;} = DateTime.Now;
    public bool IsSuccessful{get; protected set;}

    public Payment(int id, decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        Id = id;
        Amount = amount;
    }
    protected abstract bool ProcessPayment();
}


class CashPayment:Payment, IPaymentMethod
{
    public decimal CashReceived{get; private set;}
    public decimal Change => CashReceived - Amount;

    public CashPayment(int id, decimal amount, decimal cashReceived):base(id, amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(cashReceived);
        CashReceived = cashReceived;
    }

   protected override bool ProcessPayment()
    {
    if(!IsSuccessful && CashReceived >= Amount)
        {
            IsSuccessful = true;
            return true;
        }
        IsSuccessful = false;
        return false;
    }

    public bool Pay()
    {
        return ProcessPayment();
    }

    public string GetPaymentDetails()
    {
        return $"Payment:\nID: {Id}, Amount: {Amount}, Status: {IsSuccessful}";
    }

}

class CardPayment:Payment, IPaymentMethod
{
    public string CardNumber {get; private set;} = string.Empty;
    public string CardHolderName {get; private set;} = string.Empty;
    public CardPayment(int id, decimal amount, string cardNumber, string cardHolderName):base(id, amount)
    {
        if (string.IsNullOrWhiteSpace(cardHolderName))
        {
            throw new ArgumentException("Card holder name cannot be empty!");
        }
        
        if (string.IsNullOrWhiteSpace(cardNumber))
        {
            throw new ArgumentException("Card number cannot be empty!", nameof(cardNumber));
        }
        cardNumber = cardNumber.Trim();
        
        bool isValid = (cardNumber.Length == 16 && cardNumber.All(char.IsDigit));
        if(!isValid)
        {
            throw new ArgumentException("Card must be 16 digits!", nameof(cardNumber));
        }
        CardHolderName = cardHolderName.Trim();
        CardNumber = cardNumber;
    }

    protected override bool ProcessPayment()
    {
        if (!IsSuccessful)
        {
            IsSuccessful = true;
            return true;
        }
        IsSuccessful = false;
        return false;
    }
    public bool Pay()
    {
        return ProcessPayment();
    }

    public string GetPaymentDetails()
    {
        return $"Payment:\nID: {Id}, Amount: {Amount}, Status: {IsSuccessful}\nCard number: ****-****-****- {CardNumber.Substring(12, 4)}";
    }
}
