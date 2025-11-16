using Lib.Domain.Schemas;
using Lib.Shared;

namespace Lib.Domain.Services;

public interface IOrderService
{
    ValidationResultList PlaceOrder(PlaceOrderInput? input);
}