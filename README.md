# Orders API

Projeto em **.NET 9** que expõe endpoints para gerenciamento de usuários e pedidos.  
A aplicação utiliza **Dapper** para acesso ao banco de dados e está preparada para rodar com **Docker Compose** junto ao Postgres.

---

## 🚀 Tecnologias

- [.NET 9](https://dotnet.microsoft.com/)
- [Dapper](https://github.com/DapperLib/Dapper)
- [PostgreSQL](https://www.postgresql.org/)
- [Docker Compose](https://docs.docker.com/compose/)
- [Swagger / Swashbuckle](https://github.com/domaindrivendev/Swashbuckle.AspNetCore)

---

## ⚙️ Configuração

### 1. Clonar o repositório

```bash
git clone https://github.com/marvinho-tn/ordem-de-pedidos-dotnet-api.git
cd orders-api
```

### 2. Subir o banco de dados com Docker Compose

```bash
docker-compose up -d
```

Isso vai criar um container com Postgres disponível em:

- Host: `localhost`
- Porta: `5432`
- Usuário: `postgres`
- Senha: `postgres`
- Banco: `orders_dotnet_db`

### 3. Configurar a connection string

No arquivo `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "OrdersDb": "Host=localhost;Database=orders_dotnet_db;Username=postgres;Password=postgres"
  }
}
```

### 4. Rodar a aplicação

```bash
dotnet run --project src/Api
```

---

## 🔍 Swagger

Após rodar a aplicação, acesse:

- UI: [http://localhost:5000/swagger](http://localhost:5000/swagger)  
- JSON: [http://localhost:5000/swagger/v1/swagger.json](http://localhost:5000/swagger/v1/swagger.json)