using Lib.Domain.Models;
using Lib.Domain.Respositories;
using Lib.Domain.Schemas;
using Lib.Domain.Services;
using Lib.Shared;

namespace Lib.Application.Services;

public class OrderApplicationService(
    IOrderRepository orderRepository,
    IUserRepository userRepository) : IOrderService
{
    public ValidationResultList PlaceOrder(PlaceOrderInput? input)
    {
        var validationResult = new ValidationResultList();

        if (input is null)
        {
            validationResult.AddError("input", 400001);
            return validationResult;
        }

        if (input.UserId is null)
        {
            validationResult.AddError("input.userId", 422001);
            return validationResult;
        }
        
        if(!Guid.TryParse(input.UserId, out var userId))
        {
            validationResult.AddError("input.userId", 422003);
            return validationResult;
        }

        var user = userRepository.GetById(userId);

        if (user is null)
        {
            validationResult.AddError("input.userId", 422004);
            return validationResult;
        }

        if (input.TotalAmount < 0)
        {
            validationResult.AddError("input.totalAmount", 422005);
            return validationResult;
        }

        var order = new Order(
            Guid.NewGuid(),
            userId, 
            input.TotalAmount!.Value, 
            DateTime.UtcNow);
        
        orderRepository.Add(order);
        
        var output = new PlaceOrderOutput(order.Id.ToString());

        validationResult.SetResult(output);

        return validationResult;
    }
}