using Inventory.API.Model;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Inventory.API.Data
{
    public class ProductRepositry
    {
        private readonly DbConnectionFactory _connectionFactory;

        public ProductRepositry(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }


        //hard coded sql queries
        //public async Task<IEnumerable<ProductModel>> GetAllAsync()
        //{
        //    var products = new List<ProductModel>();

        //    using var connection = (SqlConnection)_connectionFactory.CreateConnection();
        //    using var command = new SqlCommand("SELECT ProductID, ProductName, Quantity, Price FROM Products", connection);

        //    await connection.OpenAsync();
        //    using var reader = await command.ExecuteReaderAsync();

        //    while (await reader.ReadAsync())
        //    {
        //        products.Add(new ProductModel
        //        {
        //            ProductID = reader.GetInt32(0),
        //            ProductName = reader.GetString(1),
        //            Quantity = reader.GetInt32(2),
        //            Price = reader.GetDecimal(3)
        //        });
        //    }

        //    return products;
        //}


        //Stored Procedure
        public async Task<IEnumerable<ProductModel>> GetAllAsync()
        {
            var products = new List<ProductModel>();

            using var connection = (SqlConnection)_connectionFactory.CreateConnection();
            using var command = new SqlCommand("dbo.GetAllProducts", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                products.Add(new ProductModel
                {
                    ProductID = reader.GetInt32(0),
                    ProductName = reader.GetString(1),
                    Quantity = reader.GetInt32(2),
                    Price = reader.GetDecimal(3)
                });
            }

            return products;
        }

        public async Task<ProductModel?> GetByIdAsync(int id)
        {
            using var connection = (SqlConnection)_connectionFactory.CreateConnection();
            using var command = new SqlCommand("SELECT ProductID, ProductName, Quantity, Price FROM Products WHERE ProductID = @ProductID", connection);

            command.Parameters.AddWithValue("@ProductID", id);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new ProductModel
                {
                    ProductID = reader.GetInt32(0),
                    ProductName = reader.GetString(1),
                    Quantity = reader.GetInt32(2),
                    Price = reader.GetDecimal(3)
                };
            }

            return null;
        }

        public async Task<int> AddAsync(ProductModel product)
        {
            using var connection = (SqlConnection)_connectionFactory.CreateConnection();
            using var command = new SqlCommand(
                @"INSERT INTO Products (ProductName, Quantity, Price)
                  VALUES (@ProductName, @Quantity, @Price);
                  SELECT SCOPE_IDENTITY();", connection);

            command.Parameters.AddWithValue("@ProductName", product.ProductName);
            command.Parameters.AddWithValue("@Quantity", product.Quantity);
            command.Parameters.AddWithValue("@Price", product.Price);

            await connection.OpenAsync();
            var result = await command.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        public async Task<bool> UpdateAsync(ProductModel product)
        {
            using var connection = (SqlConnection)_connectionFactory.CreateConnection();
            using var command = new SqlCommand(
                @"UPDATE Products
                  SET ProductName = @ProductName,
                      Quantity = @Quantity,
                      Price = @Price
                  WHERE ProductID = @ProductID", connection);

            command.Parameters.AddWithValue("@ProductID", product.ProductID);
            command.Parameters.AddWithValue("@ProductName", product.ProductName);
            command.Parameters.AddWithValue("@Quantity", product.Quantity);
            command.Parameters.AddWithValue("@Price", product.Price);

            await connection.OpenAsync();
            int rows = await command.ExecuteNonQueryAsync();
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = (SqlConnection)_connectionFactory.CreateConnection();
            using var command = new SqlCommand("DELETE FROM Products WHERE ProductID = @ProductID", connection);

            command.Parameters.AddWithValue("@ProductID", id);

            await connection.OpenAsync();
            int rows = await command.ExecuteNonQueryAsync();
            return rows > 0;
        }
    }
}
