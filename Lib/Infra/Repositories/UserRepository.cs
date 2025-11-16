using System.Data;
using Dapper;
using Lib.Domain.Models;
using Lib.Domain.Respositories;

namespace Lib.Infra.Repositories;

public class UserRepository(IDbConnection connection) : IUserRepository
{
    public User? GetById(Guid id)
    {
        var sql = "SELECT id, name, email, password_hash AS PasswordHash, created_at AS CreatedAt FROM users WHERE id = @Id";
        return connection.QueryFirstOrDefault<User>(sql, new { Id = id });
    }

    public User? GetByEmail(string email)
    {
        var sql = "SELECT id, name, email, password_hash AS PasswordHash, created_at AS CreatedAt FROM users WHERE email = @Email";
        return connection.QueryFirstOrDefault<User>(sql, new { Email = email });
    }

    public void Add(User user)
    {
        var sql = @"
                INSERT INTO users (id, name, email, password_hash, created_at)
                VALUES (@Id, @Name, @Email, @PasswordHash, @CreatedAt)";
            
        connection.Execute(sql, user);
    }
}