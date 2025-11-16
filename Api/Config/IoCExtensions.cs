using System.Data;
using Lib.Application.Services;
using Lib.Domain.Respositories;
using Lib.Domain.Services;
using Lib.Infra.Config;
using Lib.Infra.Repositories;
using Npgsql;

namespace Api.Config;

public static class IoCExtensions
{
    public static void AddLib(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IOrderService, OrderApplicationService>();
        services.AddScoped<IUserService, UserApplicationService>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        
        var connectionString = configuration.GetConnectionString("OrdersDb");
        
        services.AddScoped<IDbConnection>(sp =>
        {
            var conn = new NpgsqlConnection(connectionString);
            conn.Open();
            
            var schemaInitializer = new SchemaInitializer(conn);
            schemaInitializer.InitSchema();

            return conn;
        });
    }
}