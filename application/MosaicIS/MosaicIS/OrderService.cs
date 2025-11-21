using MosaicIS.Core.DAL;
using MosaicIS.Core.Models;
using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace MosaicIS.Core.BLL.Services
{
    public class OrderService
    {
        public OrderStatistics GetOrderStatistics()
        {
            var stats = new OrderStatistics();

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    // Общее количество заказов
                    string totalSql = "SELECT COUNT(*) FROM Orders";
                    using (var cmd = new SQLiteCommand(totalSql, conn))
                    {
                        stats.TotalOrders = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // Заказы в обработке (все кроме completed и cancelled)
                    string pendingSql = "SELECT COUNT(*) FROM Orders WHERE Status NOT IN ('completed', 'cancelled')";
                    using (var cmd = new SQLiteCommand(pendingSql, conn))
                    {
                        stats.PendingOrders = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // Завершенные заказы
                    string completedSql = "SELECT COUNT(*) FROM Orders WHERE Status = 'completed'";
                    using (var cmd = new SQLiteCommand(completedSql, conn))
                    {
                        stats.CompletedOrders = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // Общая выручка
                    string revenueSql = "SELECT COALESCE(SUM(FinalAmount), 0) FROM Orders WHERE Status = 'completed'";
                    using (var cmd = new SQLiteCommand(revenueSql, conn))
                    {
                        stats.TotalRevenue = Convert.ToDecimal(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                stats.TotalOrders = 0;
                stats.PendingOrders = 0;
                stats.CompletedOrders = 0;
                stats.TotalRevenue = 0;

                System.Diagnostics.Debug.WriteLine($"Ошибка получения статистики заказов: {ex.Message}");
            }

            return stats;
        }

        public List<Order> GetAllOrders()
        {
            var orders = new List<Order>();

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                SELECT 
                    o.OrderID,
                    o.PartnerID,
                    o.ManagerID,
                    o.OrderDate,
                    o.Status,
                    o.TotalAmount,
                    o.DiscountPercent,
                    o.FinalAmount,
                    o.PrepaymentAmount,
                    o.PrepaymentDate,
                    o.FullPaymentDate,
                    o.ProductionStartDate,
                    o.CompletionDate,
                    o.DeliveryType,
                    o.DeliveryAddress,
                    o.CancellationReason,
                    p.CompanyName as PartnerName,
                    u.Username as ManagerName
                FROM Orders o 
                LEFT JOIN Partners p ON o.PartnerID = p.PartnerID 
                LEFT JOIN Users u ON o.ManagerID = u.UserID
                ORDER BY o.OrderDate DESC";

                    using (var cmd = new SQLiteCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var order = new Order
                            {
                                OrderID = reader.GetInt32(0),
                                PartnerID = reader.GetInt32(1),
                                ManagerID = reader.GetInt32(2),
                                OrderDate = reader.GetDateTime(3),
                                Status = reader.GetString(4),
                                TotalAmount = reader.IsDBNull(5) ? 0 : reader.GetDecimal(5),
                                DiscountPercent = reader.IsDBNull(6) ? 0 : reader.GetDecimal(6),
                                FinalAmount = reader.IsDBNull(7) ? 0 : reader.GetDecimal(7),
                                PartnerName = reader.IsDBNull(16) ? "" : reader.GetString(16),
                                ManagerName = reader.IsDBNull(17) ? "" : reader.GetString(17)
                            };
                            orders.Add(order);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки заказов: {ex.Message}");
            }

            return orders;
        }
    }
}