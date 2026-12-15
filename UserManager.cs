namespace ECommers.UserManage;
using ECommers.User;
class UserManager
{
     private readonly List<User> _users = [];
    public bool AddUser(User user)
    {
        ArgumentNullException.ThrowIfNull(user);
        if(!_users.Exists(u => u.Id == user.Id))
        {
            _users.Add(user);
            return true;
        }
        throw new InvalidOperationException("This user ID already exists in the list!");
    }

    public bool RemoveUser(int id)
    {
        User? user = _users.Find(u => u.Id == id);
        if(user != null)
        {
            _users.Remove(user);
            return true;
        }
        else
        {
            throw new InvalidOperationException("User ID was not found!");
        }
    }

    public User? GetUserById(int id)
    {
        User? user = _users.Find(p => p.Id == id);
        return user;
    }

    public List<User> GetAllUsers()
    {
        List<User> copy = new List<User>(_users);
        return copy;
    }

    public List<User> SearchUsers(string keyword)
    {
        List<User> result = _users.FindAll(p => p.FullName.Contains(keyword, StringComparison.OrdinalIgnoreCase) || p.Email.Contains(keyword, StringComparison.OrdinalIgnoreCase)); 
        return result;
    }

}