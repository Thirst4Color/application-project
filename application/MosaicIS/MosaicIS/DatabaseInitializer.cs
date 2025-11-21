using System.IO;
using System.Data.SQLite;

namespace MosaicIS.UI
{
    public static class DatabaseInitializer
    {
        private static string databasePath = "up.db";

        public static void Initialize()
        {
            if (!File.Exists(databasePath))
            {
                SQLiteConnection.CreateFile(databasePath);
                CreateTables();
                InsertInitialData();
            }
        }

        private static void CreateTables()
        {
            // Здесь код создания таблиц из предыдущего SQL скрипта
            using (var connection = new SQLiteConnection($"Data Source=up.db"))
            {
                connection.Open();
                // Выполнение SQL для создания таблиц
            }
        }

        private static void InsertInitialData()
        {
            // Вставка начальных данных (администратор и т.д.)
        }
    }
}