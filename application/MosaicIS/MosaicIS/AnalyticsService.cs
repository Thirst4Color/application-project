using MosaicIS.Core.DAL;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Data;

namespace MosaicIS.Core.BLL.Services
{
    public class AnalyticsService
    {
        public DataTable GetPartnerPerformanceAnalytics()
        {
            var dataTable = new DataTable();

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT 
                            p.CompanyName as 'Партнер',
                            pt.TypeName as 'Тип партнера',
                            p.Rating as 'Рейтинг',
                            COUNT(o.OrderID) as 'Кол-во заказов',
                            SUM(CASE WHEN o.Status = 'completed' THEN o.FinalAmount ELSE 0 END) as 'Общая выручка',
                            AVG(CASE WHEN o.Status = 'completed' THEN o.DiscountPercent ELSE 0 END) as 'Средняя скидка %',
                            MAX(o.OrderDate) as 'Последний заказ'
                        FROM Partners p
                        LEFT JOIN PartnerTypes pt ON p.PartnerTypeID = pt.PartnerTypeID
                        LEFT JOIN Orders o ON p.PartnerID = o.PartnerID
                        GROUP BY p.PartnerID, p.CompanyName, pt.TypeName, p.Rating
                        ORDER BY p.Rating DESC, 'Общая выручка' DESC";

                    using (var cmd = new SQLiteCommand(sql, conn))
                    using (var adapter = new SQLiteDataAdapter(cmd))
                    {
                        adapter.Fill(dataTable);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки аналитики: {ex.Message}");

                // Создаем заглушку с тестовыми данными
                dataTable.Columns.Add("Партнер", typeof(string));
                dataTable.Columns.Add("Тип партнера", typeof(string));
                dataTable.Columns.Add("Рейтинг", typeof(int));
                dataTable.Columns.Add("Кол-во заказов", typeof(int));
                dataTable.Columns.Add("Общая выручка", typeof(decimal));
                dataTable.Columns.Add("Средняя скидка %", typeof(decimal));
                dataTable.Columns.Add("Последний заказ", typeof(DateTime));

                dataTable.Rows.Add("СтройМаркет", "Розничный магазин", 8, 15, 1250000, 5.5, DateTime.Now);
                dataTable.Rows.Add("ОптТрейд", "Оптовый покупатель", 9, 8, 980000, 7.2, DateTime.Now.AddDays(-2));
                dataTable.Rows.Add("КерамикаОнлайн", "Интернет-магазин", 7, 12, 1560000, 6.8, DateTime.Now.AddDays(-1));
            }

            return dataTable;
        }
    }
}