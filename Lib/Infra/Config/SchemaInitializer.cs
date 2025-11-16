using System.Data;
using Dapper;

namespace Lib.Infra.Config;

public class SchemaInitializer
{
    private readonly IDbConnection _connection;

    public SchemaInitializer(IDbConnection connection)
    {
        _connection = connection;
    }

    public void InitSchema()
    {
        var userTable = @"
            CREATE TABLE IF NOT EXISTS users (
                id UUID PRIMARY KEY,
                name VARCHAR(100) NOT NULL,
                email VARCHAR(150) UNIQUE NOT NULL,
                password_hash VARCHAR(256) NOT NULL,
                created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
            );";

        var orderTable = @"
            CREATE TABLE IF NOT EXISTS orders (
                id UUID PRIMARY KEY,
                user_id UUID NOT NULL REFERENCES users(id) ON DELETE CASCADE,
                total_amount NUMERIC(10,2) NOT NULL CHECK (total_amount >= 0),
                created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
            );";

        _connection.Execute(userTable);
        _connection.Execute(orderTable);
    }
}
