using CQRS.Application.Commands;
using CQRS.Infrastructure.Context;
using Dapper;

namespace CQRS.Application.Handlers
{
    public class CreateProductHandler
    {
        private readonly DapperContext _context;

        public CreateProductHandler(DapperContext context) => _context = context;

        public async Task<int> Handle(CreateProductCommand command)
        {
            var sql = @"INSERT INTO Products (name, Price)
                        VALUES (@Name, @Price);
                        SELECT CAST(SCOPE_IDENTITY() as int)";

            using var connection = _context.CreateConnection();

            var id = await connection.QuerySingleAsync<int>(sql, new { command.Name, command.Price });

            return id;
        }
    }
}
