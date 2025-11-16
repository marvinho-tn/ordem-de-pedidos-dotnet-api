using Lib.Domain.Models;

namespace Lib.Domain.Respositories;

public interface IUserRepository
{
    User? GetById(Guid id);
    void Add(User user);
    User? GetByEmail(string email);
}