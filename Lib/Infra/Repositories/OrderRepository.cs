using System.Data;
using Dapper;
using Lib.Domain.Models;
using Lib.Domain.Respositories;

namespace Lib.Infra.Repositories;

public class OrderRepository(IDbConnection connection) : IOrderRepository
{
    public void Add(Order order)
    {
        var sql = @"
                INSERT INTO orders (id, user_id, total_amount, created_at)
                VALUES (@Id, @UserId, @TotalAmount, @CreatedAt)";
            
        connection.Execute(sql, order);
    }
}