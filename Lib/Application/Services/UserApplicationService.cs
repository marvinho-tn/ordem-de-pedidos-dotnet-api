using Lib.Domain.Models;
using Lib.Domain.Respositories;
using Lib.Domain.Schemas;
using Lib.Domain.Services;
using Lib.Shared;

namespace Lib.Application.Services;

public class UserApplicationService(IUserRepository userRepository) : IUserService
{
    public ValidationResultList CreateUser(CreateUserInput? input)
    {
        var validationResult = new ValidationResultList();

        if (input is null)
        {
            validationResult.AddError("input", 400001);
            return validationResult;
        }
        
        if (string.IsNullOrWhiteSpace(input.Name))
        {
            validationResult.AddError("input.name", 422006);
        }
        else if (input.Name.Length < 5)
        {
            validationResult.AddError("input.name", 422007);
        }

        if (string.IsNullOrWhiteSpace(input.Password))
        {
            validationResult.AddError("input.password", 422008);
        }
        else if (!PasswordUtils.IsValidPassword(input.Password))
        {
            validationResult.AddError("input.password", 422009);
        }

        if (string.IsNullOrWhiteSpace(input.Email))
        {
            validationResult.AddError("input.email", 422010);
        }
        else if (!EmailUtils.IsValidEmail(input.Email))
        {
            validationResult.AddError("input.email", 422011);
        }

        if (!validationResult.IsValid)
        {
            return validationResult;
        }
        
        var user = userRepository.GetByEmail(input.Email!);

        if (user is not null)
        {
            validationResult.AddError("input.email", 422012);
            return validationResult;
        }
        
        var hashedPassword = PasswordUtils.HashPassword(input.Password!);
        
        user = new User(
            Guid.NewGuid(),
            input.Name!,
            input.Email!,
            hashedPassword,
            DateTime.UtcNow
        );
        
        userRepository.Add(user);

        var output = new CreateUserOutput(user.Id.ToString());
        
        validationResult.SetResult(output);
        
        return validationResult;
    }

    public ValidationResultList GetUserByEmail(string? email)
    {
        var validationResult = new ValidationResultList();
        
        if (string.IsNullOrWhiteSpace(email))
        {
            validationResult.AddError("email", 422010);
        }
        else if (!EmailUtils.IsValidEmail(email))
        {
            validationResult.AddError("email", 422011);
        }

        if (!validationResult.IsValid)
        {
            return validationResult;
        }
        
        var user = userRepository.GetByEmail(email!);

        if (user is null)
        {
            validationResult.AddError("email", 404001);
            return validationResult;
        }

        var output = new GetUserByEmailOutput(
            user.Id.ToString(),
            user.Name,
            user.Email
        );
        
        validationResult.SetResult(output);

        return validationResult;
    }
}