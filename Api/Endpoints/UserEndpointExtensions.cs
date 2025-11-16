using Lib.Domain.Schemas;
using Lib.Domain.Services;
using Lib.Shared;

namespace Api.Endpoints;

public static class UserEndpointExtensions
{
    public static void AddUserEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/users", (CreateUserInput input, IUserService service) =>
        {
            var result = service.CreateUser(input);

            if (result.IsValid)
            {
                return Results.Ok(result);
            }
            else
            {
                return Results.Json(result, statusCode: result.HttpStatusCode);
            }
        })
        .WithName("CreateUser")
        .WithTags("Users")
        .Produces<ValidationResultList>(StatusCodes.Status200OK)
        .Produces<ValidationResultList>(StatusCodes.Status400BadRequest)
        .Produces<ValidationResultList>(StatusCodes.Status422UnprocessableEntity);


        endpoints.MapGet("/users/{email}", (string email, IUserService service) =>
        {
            var result = service.GetUserByEmail(email);

            if (result.IsValid)
            {
                return Results.Ok(result);
            }
            else
            {
                return Results.Json(result, statusCode: result.HttpStatusCode);
            }
        })
        .WithName("GetUserByEmail")
        .WithTags("Users")
        .Produces<ValidationResultList>(StatusCodes.Status200OK)
        .Produces<ValidationResultList>(StatusCodes.Status400BadRequest)
        .Produces<ValidationResultList>(StatusCodes.Status404NotFound);
    }
}