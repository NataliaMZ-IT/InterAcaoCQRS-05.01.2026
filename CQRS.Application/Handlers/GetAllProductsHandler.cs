using CQRS.Domain.DTOs;
using CQRS.Infrastructure.Context;
using Dapper;

namespace CQRS.Application.Handlers
{
    public class GetAllProductsHandler
    {
        private readonly DapperContext _context;

        public GetAllProductsHandler(DapperContext context) => _context = context;

        public async Task<List<ProductDTO>> Handle()
        {
            var query = @"SELECT Name, Price FROM Products";

            using var connection = _context.CreateConnection();

            var products = await connection.QueryAsync<ProductDTO>(query);

            return products.ToList();
        }
    }
}
