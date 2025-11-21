using MosaicIS.Core.DAL;
using MosaicIS.Core.Models;
using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace MosaicIS.Core.BLL.Services
{
    public class ProductService
    {
        public List<Product> GetAvailableProducts()
        {
            var products = new List<Product>();

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    // Простой запрос для тестирования
                    string sql = "SELECT * FROM Products WHERE IsActive = 1";

                    using (var cmd = new SQLiteCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            products.Add(new Product
                            {
                                ProductID = reader.GetInt32(reader.GetOrdinal("ProductID")),
                                Name = reader.GetString(reader.GetOrdinal("Name")),
                                Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? "" : reader.GetString(reader.GetOrdinal("Description")),
                                MinimalPrice = reader.IsDBNull(reader.GetOrdinal("MinimalPrice")) ? 0 : reader.GetDecimal(reader.GetOrdinal("MinimalPrice")),
                                ProductType = "Тестовый тип" // Временно
                            });
                        }
                    }

                    // Если нет данных, создаем тестовые объекты
                    if (products.Count == 0)
                    {
                        products.Add(new Product { ProductID = 1, Name = "Тестовый продукт 1", Description = "Описание 1", MinimalPrice = 1000, ProductType = "Тест" });
                        products.Add(new Product { ProductID = 2, Name = "Тестовый продукт 2", Description = "Описание 2", MinimalPrice = 1500, ProductType = "Тест" });
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки продукции: {ex.Message}");

                // Создаем тестовые данные при ошибке
                products.Add(new Product { ProductID = 1, Name = "Тестовый продукт (ошибка БД)", Description = "Ошибка: " + ex.Message, MinimalPrice = 1000, ProductType = "Тест" });
            }

            return products;
        }
    }
}