using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

/// <summary>
/// Servicio de gestión de usuarios con almacenamiento en memoria.
/// </summary>
public class UserService : IUserService
{
    private readonly List<User> _users = new();

    public UserService()
    {
        // Datos de ejemplo para pruebas
        _users.Add(new User
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Name = "Admin Sistema",
            Email = "admin@example.com",
            Age = 30,
            Role = "admin"
        });
        _users.Add(new User
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            Name = "Usuario Demo",
            Email = "usuario@example.com",
            Age = 25,
            Role = "user"
        });
    }

    public IEnumerable<User> GetAll() => _users.AsReadOnly();

    public User? GetById(Guid id) =>
        _users.FirstOrDefault(u => u.Id == id);

    public User Create(User user)
    {
        _users.Add(user);
        return user;
    }

    public User? Update(Guid id, UpdateUserRequest request)
    {
        var user = GetById(id);
        if (user is null) return null;

        if (request.Name is not null) user.Name = request.Name;
        if (request.Email is not null) user.Email = request.Email;
        if (request.Age.HasValue) user.Age = request.Age.Value;
        if (request.Role is not null) user.Role = request.Role;
        user.UpdatedAt = DateTime.UtcNow;

        return user;
    }

    public bool Delete(Guid id)
    {
        var user = GetById(id);
        if (user is null) return false;
        _users.Remove(user);
        return true;
    }

    public bool EmailExists(string email, Guid? excludeId = null) =>
        _users.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)
                        && u.Id != excludeId);
}
