using System.Collections.Generic;
using System;
using Microsoft.Data.Sqlite;
using AheraTaera.Domain;
namespace AheraTaera.Infrastructure.Repositories
{
    public class IProductRepository : ProductRepository
    {
        public IEnumerable<Product> GetAll()
        {
            var products = new List<Product>();
            using var conn = SqliteFactory.CreateConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Product;";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                products.Add(new Product
                {
                    ProductId = reader.GetInt32(reader.GetOrdinal("ProductId")),
                    Name = reader.GetString(reader.GetOrdinal("Name")),
                    PriceCents = reader.GetInt32(reader.GetOrdinal("PriceCents")),
                    Stock = reader.GetInt32(reader.GetOrdinal("Stock"))
                });
            }
            return products;
        }

        public Product? GetById(int id)
        {
            using var conn = SqliteFactory.CreateConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Product WHERE ProductId = $id;";
            cmd.Parameters.AddWithValue("$id", id);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Product
                {
                    ProductId = reader.GetInt32(reader.GetOrdinal("ProductId")),
                    Name = reader.GetString(reader.GetOrdinal("Name")),
                    PriceCents = reader.GetInt32(reader.GetOrdinal("PriceCents")),
                    Stock = reader.GetInt32(reader.GetOrdinal("Stock"))
                };
            }
            return null;
        }

        public int Add(Product p)
        {
            using var conn = SqliteFactory.CreateConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Product (Name, PriceCents, Stock)
                VALUES ($name, $price, $stock);
                SELECT last_insert_rowid();";
            cmd.Parameters.AddWithValue("$name", p.Name);
            cmd.Parameters.AddWithValue("$price", p.PriceCents);
            cmd.Parameters.AddWithValue("$stock", p.Stock);

            return (int)(long)cmd.ExecuteScalar();
        }

        public void UpdateStock(int productId, int newStock)
        {
            using var conn = SqliteFactory.CreateConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Product SET Stock = $stock WHERE ProductId = $id;";
            cmd.Parameters.AddWithValue("$stock", newStock);
            cmd.Parameters.AddWithValue("$id", productId);
            cmd.ExecuteNonQuery();
        }
    }
}