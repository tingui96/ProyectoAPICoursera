using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

public interface IUserService
{
    IEnumerable<User> GetAll();
    User? GetById(Guid id);
    User Create(User user);
    User? Update(Guid id, UpdateUserRequest request);
    bool Delete(Guid id);
    bool EmailExists(string email, Guid? excludeId = null);
}
