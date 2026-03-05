namespace CSharpApp.Services;

public class UserService
{
    private List<Models.User> _users = new();

    public void AddUser(Models.User user)
    {
        _users.Add(user);
        Console.WriteLine($"User '{user.Name}' added successfully.");
    }

    public Models.User? GetUser(int id)
    {
        return _users.FirstOrDefault(u => u.Id == id);
    }

    public List<Models.User> GetAllUsers()
    {
        return new List<Models.User>(_users);
    }
}
