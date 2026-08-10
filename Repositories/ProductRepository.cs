using Microsoft.Data.SqlClient;
using MyInternProject.Data;
using MyInternProject.Models;
using System.Runtime.InteropServices;

namespace MyInternProject.Repositories;

public class ProductRepository : IProductRepository
{
    // produsct Repo عشان اعرف استخدمه داخل 
    private readonly DatabaseConnection _databaseConnection;

    public ProductRepository(DatabaseConnection databaseConnection)
    {
        _databaseConnection = databaseConnection;
    }

    public async Task <IEnumerable<Product>> GetAllAsync()
    {
        var products = new List<Product>();

        using var connection = _databaseConnection.CreateConnection();

        await connection.OpenAsync();
        
        // openAsync()  open coonection between API and Sql Server 

        const string sql = "SELECT * FROM Products";
         

        using var command = new SqlCommand(sql, connection);

        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            products.Add(new Product
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                Description = reader.IsDBNull(reader.GetOrdinal("Description"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Description")),
                Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                QuantityInStock = reader.GetInt32(reader.GetOrdinal("QuantityInStock")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                UpdateAt = reader.IsDBNull(reader.GetOrdinal("UpdateAt"))
                    ? null
                    : reader.GetDateTime(reader.GetOrdinal("UpdateAt"))
            });
        }

        return products;

        //  services علشان تروح لل   
    }


    public async Task<Product?> GetByIdasync(int id)
    {
        Product? product = null;

        using var connection = _databaseConnection.CreateConnection();

        await connection.OpenAsync();

        const string sql = "SELECT * FROM Products WHERE Id = @Id";

        using var command = new SqlCommand(sql, connection);

        command.Parameters.AddWithValue("@Id", id);

        using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            product = new Product
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),

                Name = reader.GetString(reader.GetOrdinal("Name")),

                Description = reader.IsDBNull(reader.GetOrdinal("Description"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Description")),

                Price = reader.GetDecimal(reader.GetOrdinal("Price")),

                QuantityInStock = reader.GetInt32(
                    reader.GetOrdinal("QuantityInStock")),

                IsActive = reader.GetBoolean(
                    reader.GetOrdinal("IsActive")),

                CreatedAt = reader.GetDateTime(
                    reader.GetOrdinal("CreatedAt")),

                UpdateAt = reader.IsDBNull(reader.GetOrdinal("UpdateAt"))
                    ? null
                    : reader.GetDateTime(
                        reader.GetOrdinal("UpdateAt"))
            };
        }

        return product;
    }


    public async Task<bool> Addasync(Product product)
    {
       
        if (product != null)
        {
            using var connection = _databaseConnection.CreateConnection();

            await connection.OpenAsync();
            const string sql = "INSERT INTO Products(Name, Description, Price, QuantityInStock, IsActive, CreatedAt,UpdateAt)VALUES(@Name, @Description, @Price, @QuantityInStock, @IsActive, @CreatedAt,@UpdateAt)";

            using var command = new SqlCommand(sql, connection);
        
            command.Parameters.AddWithValue("@Name", product.Name);
            command.Parameters.AddWithValue("@Description", (object?)product.Description ?? DBNull.Value);
            command.Parameters.AddWithValue("@Price", product.Price);
            command.Parameters.AddWithValue("@QuantityInStock", product.QuantityInStock);
            command.Parameters.AddWithValue("@IsActive", product.IsActive);
            command.Parameters.AddWithValue("@CreatedAt", product.CreatedAt);
            command.Parameters.AddWithValue("@UpdateAt", (object?)product.UpdateAt ?? DBNull.Value);
            var rowsAffected = await command.ExecuteNonQueryAsync();

            if (rowsAffected > 0)
            {
                return true;
            }
            return false;

        }
        return false;
    }



    public async Task<bool> Updateasync(int id, Product product)
    {
        using var connection = _databaseConnection.CreateConnection();

        string query = @"
        UPDATE Products
        SET
            Name = @Name,
            Description = @Description,
            Price = @Price,
            QuantityInStock = @QuantityInStock,
            IsActive = @IsActive,
            UpdateAt = @UpdateAt
        WHERE Id = @Id";

        using SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@Id", id);
        command.Parameters.AddWithValue("@Name", product.Name);

        command.Parameters.AddWithValue(
            "@Description",
            (object?)product.Description ?? DBNull.Value
        );

        command.Parameters.AddWithValue("@Price", product.Price);
        command.Parameters.AddWithValue("@QuantityInStock", product.QuantityInStock);
        command.Parameters.AddWithValue("@IsActive", product.IsActive);
        command.Parameters.AddWithValue("@UpdateAt", DateTime.UtcNow);

        await connection.OpenAsync();

        int rowsAffected = await command.ExecuteNonQueryAsync();

        return rowsAffected > 0;
    }



    public async Task<bool>Deleteasync(int id)
    {
        using var connection = _databaseConnection.CreateConnection();

        await connection.OpenAsync();
        const string sql = "DELETE FROM Products where Id = @id";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);
        var rowsAffected = await command.ExecuteNonQueryAsync();
        if (rowsAffected > 0)
        {
            return true;
        }

        return false;
    }


}
