using Lib.Domain.Schemas;
using Lib.Domain.Services;
using Lib.Shared;

namespace Api.Endpoints;

public static class OrderEndpointExtensions
{
    public static void AddOrderEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/orders", (PlaceOrderInput input, IOrderService service) =>
        {
            var result = service.PlaceOrder(input);

            if (result.IsValid)
            {
                return Results.Ok(result);
            }
            else
            {
                return Results.Json(result, statusCode: result.HttpStatusCode);
            }
        })
        .WithName("PlaceOrder")
        .WithTags("Orders")
        .Produces<ValidationResultList>(StatusCodes.Status200OK)
        .Produces<ValidationResultList>(StatusCodes.Status400BadRequest)
        .Produces<ValidationResultList>(StatusCodes.Status422UnprocessableEntity)
        .Produces<ValidationResultList>(StatusCodes.Status404NotFound);
    }
}