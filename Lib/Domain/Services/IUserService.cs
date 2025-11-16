using Lib.Domain.Schemas;
using Lib.Shared;

namespace Lib.Domain.Services;

public interface IUserService
{
    ValidationResultList CreateUser(CreateUserInput? input);
    ValidationResultList GetUserByEmail(string? email);
}