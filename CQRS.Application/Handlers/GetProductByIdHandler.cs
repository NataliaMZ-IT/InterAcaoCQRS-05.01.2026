using CQRS.Domain.DTOs;
using CQRS.Infrastructure.Context;
using Dapper;

namespace CQRS.Application.Handlers
{
    public class GetProductByIdHandler
    {
        private readonly DapperContext _context;
        public GetProductByIdHandler(DapperContext context) => _context = context;

        public async Task<ProductDTO?> Handle(int id)
        {
            var query = @"SELECT Name, Price
                          FROM Products WHERE Id = @Id";

            using var connection = _context.CreateConnection();

            var product = await connection.QuerySingleOrDefaultAsync<ProductDTO>(query, new {Id = id});

            return product;
        }
    }
}
