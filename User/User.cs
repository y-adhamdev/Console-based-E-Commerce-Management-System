namespace ECommers.User;
class User
{
    private int _id;
    private string _fullName = string.Empty;
    private string _email = string.Empty;
    private string _phoneNumber = string.Empty;
    public DateTime CreatedAt{get; private set;}

    public User(int id, string fullName, string email, string phoneNumber)
    {
        Id = id;
        FullName = fullName;
        Email = email;
        PhoneNumber = phoneNumber;
        CreatedAt = DateTime.Now;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"ID: {Id}");
        Console.WriteLine($"Full name: {FullName}");
        Console.WriteLine($"Email: {Email}");
        Console.WriteLine($"Phone number: {PhoneNumber}");
        Console.WriteLine($"Created date: {CreatedAt}");
    }


    public int Id
    {
        get => _id;
        private set
        {
            if(value <= 0)
            {
                throw new ArgumentException("User ID must be greater than zero!");
            }
            _id = value;
        }
    }

    public string FullName
    {
        get => _fullName;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("User name cannot be empty!");
            }
            _fullName = value.Trim();
        }
    }
    public string Email
    {
        get => _email;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("User email cannot be empty!");
            }
            _email = value.Trim();
        }
    }

    public string PhoneNumber
    {
        get => _phoneNumber;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("User phone number cannot be empty!");
            }
            _phoneNumber = value.Trim();
        }
    }


    


}