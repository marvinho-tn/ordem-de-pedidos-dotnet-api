using Lib.Domain.Models;

namespace Lib.Domain.Respositories;

public interface IOrderRepository
{
    void Add(Order order);
}