using System.Data.SQLite;
using System.IO;
using System.Reflection;

namespace MosaicIS.Core.DAL
{
    public static class DatabaseHelper
    {
        private static string _databasePath;
        private static string _connectionString;

        static DatabaseHelper()
        {
            // Получаем путь к папке с исполняемым файлом
            var executablePath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            _databasePath = Path.Combine(executablePath, "up.db");
            _connectionString = $"Data Source=up.db;Version=3;";
        }

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(_connectionString);
        }

        public static void InitializeDatabase()
        {
            if (!File.Exists(_databasePath))
            {
                SQLiteConnection.CreateFile(_databasePath);
                CreateTables();
                InsertTestData();
            }
        }

        private static void CreateTables()
        {
            using (var conn = GetConnection())
            {
                conn.Open();

                string sql = @"
        CREATE TABLE IF NOT EXISTS Employees (
            EmployeeID INTEGER PRIMARY KEY AUTOINCREMENT,
            LastName TEXT NOT NULL,
            FirstName TEXT NOT NULL,
            MiddleName TEXT,
            BirthDate DATE NOT NULL,
            PassportSeries TEXT NOT NULL,
            PassportNumber TEXT NOT NULL,
            BankAccount TEXT,
            FamilyStatus TEXT,
            HealthInfo TEXT,
            HireDate DATETIME DEFAULT CURRENT_TIMESTAMP,
            IsActive BOOLEAN DEFAULT 1
        );

        CREATE TABLE IF NOT EXISTS Users (
            UserID INTEGER PRIMARY KEY AUTOINCREMENT,
            EmployeeID INTEGER NOT NULL,
            Username TEXT NOT NULL UNIQUE,
            PasswordHash TEXT NOT NULL,
            Role TEXT NOT NULL CHECK (Role IN ('manager', 'employee', 'admin', 'analyst', 'production_master')),
            CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
            LastLogin DATETIME,
            FOREIGN KEY (EmployeeID) REFERENCES Employees(EmployeeID)
        );

        CREATE TABLE IF NOT EXISTS PartnerTypes (
            PartnerTypeID INTEGER PRIMARY KEY AUTOINCREMENT,
            TypeName TEXT NOT NULL UNIQUE,
            Description TEXT
        );

        CREATE TABLE IF NOT EXISTS Partners (
            PartnerID INTEGER PRIMARY KEY AUTOINCREMENT,
            PartnerTypeID INTEGER NOT NULL,
            CompanyName TEXT NOT NULL,
            LegalAddress TEXT NOT NULL,
            INN TEXT NOT NULL UNIQUE,
            DirectorName TEXT NOT NULL,
            Phone TEXT,
            Email TEXT,
            Logo BLOB,
            Rating INTEGER DEFAULT 0 CHECK (Rating >= 0 AND Rating <= 10),
            CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
            FOREIGN KEY (PartnerTypeID) REFERENCES PartnerTypes(PartnerTypeID)
        );

        CREATE TABLE IF NOT EXISTS Orders (
    OrderID INTEGER PRIMARY KEY AUTOINCREMENT,
    PartnerID INTEGER NOT NULL,
    ManagerID INTEGER NOT NULL,
    OrderDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    Status TEXT NOT NULL DEFAULT 'created' CHECK (Status IN ('created', 'pending', 'approved', 'prepaid', 'in_production', 'ready', 'shipped', 'completed', 'cancelled')),
    TotalAmount REAL CHECK (TotalAmount >= 0),
    DiscountPercent REAL DEFAULT 0 CHECK (DiscountPercent >= 0 AND DiscountPercent <= 100),
    FinalAmount REAL CHECK (FinalAmount >= 0),
    PrepaymentAmount REAL DEFAULT 0 CHECK (PrepaymentAmount >= 0),
    PrepaymentDate DATETIME,
    FullPaymentDate DATETIME,
    ProductionStartDate DATETIME,
    CompletionDate DATETIME,
    DeliveryType TEXT CHECK (DeliveryType IN ('delivery', 'pickup')),
    DeliveryAddress TEXT,
    CancellationReason TEXT,
    FOREIGN KEY (PartnerID) REFERENCES Partners(PartnerID),
    FOREIGN KEY (ManagerID) REFERENCES Users(UserID)
);
-- Таблица типов продукции
            CREATE TABLE IF NOT EXISTS ProductTypes (
                ProductTypeID INTEGER PRIMARY KEY AUTOINCREMENT,
                TypeName TEXT NOT NULL UNIQUE,
                Description TEXT
            );

            -- Таблица продукции
            CREATE TABLE IF NOT EXISTS Products (
                ProductID INTEGER PRIMARY KEY AUTOINCREMENT,
                ProductTypeID INTEGER,
                Name TEXT NOT NULL,
                Description TEXT,
                MinimalPrice REAL CHECK (MinimalPrice >= 0),
                PackageSize TEXT,
                Weight REAL,
                CertificateNumber TEXT,
                IsActive BOOLEAN DEFAULT 1,
                CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
                FOREIGN KEY (ProductTypeID) REFERENCES ProductTypes(ProductTypeID)
            );

            -- Таблица материалов (если нужно для аналитики)
            CREATE TABLE IF NOT EXISTS Materials (
                MaterialID INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Description TEXT,
                UnitPrice REAL CHECK (UnitPrice >= 0),
                QuantityInStock INTEGER DEFAULT 0,
                MinQuantity INTEGER DEFAULT 0,
                UnitOfMeasure TEXT DEFAULT 'шт',
                IsActive BOOLEAN DEFAULT 1
            );";

                using (var command = new SQLiteCommand(sql, conn))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        private static void InsertTestData()
        {
            using (var conn = GetConnection())
            {
                conn.Open();

                string sql = @"
        -- Очищаем таблицы перед вставкой (опционально)
        DELETE FROM Orders;
        DELETE FROM Partners;
        DELETE FROM Users;
        DELETE FROM Employees;
        DELETE FROM PartnerTypes;

        -- Вставляем типы партнеров
        INSERT INTO PartnerTypes (TypeName, Description) VALUES 
        ('Розничный магазин', 'Розничные точки продаж'),
        ('Оптовый покупатель', 'Крупные оптовые компании'),
        ('Интернет-магазин', 'Онлайн-продавцы');

        -- Вставляем сотрудников
        INSERT INTO Employees (LastName, FirstName, MiddleName, BirthDate, PassportSeries, PassportNumber, BankAccount, FamilyStatus) VALUES 
        ('Иванов', 'Иван', 'Иванович', '1985-03-15', '4510', '123456', '40702810000000001234', 'Женат'),
        ('Петрова', 'Мария', 'Сергеевна', '1990-07-22', '4511', '654321', '40702810000000005678', 'Не замужем'),
        ('Сидоров', 'Алексей', 'Петрович', '1988-11-05', '4512', '789012', '40702810000000009012', 'Женат');

        -- Вставляем пользователей
        INSERT INTO Users (EmployeeID, Username, PasswordHash, Role) VALUES 
        (1, 'admin', 'admin', 'admin'),
        (2, 'manager', 'manager', 'manager'),
        (3, 'analyst', 'analyst', 'analyst');

        -- Вставляем партнеров
        INSERT INTO Partners (PartnerTypeID, CompanyName, LegalAddress, INN, DirectorName, Phone, Email, Rating) VALUES 
        (1, 'СтройМаркет', 'г. Москва, ул. Строителей, 1', '7712345678', 'Петров П.П.', '+79991234567', 'info@stroymarket.ru', 8),
        (2, 'ОптТрейд', 'г. Санкт-Петербург, Невский пр., 100', '7812345678', 'Сидоров С.С.', '+79997654321', 'order@opttrade.ru', 9),
        (3, 'КерамикаОнлайн', 'г. Екатеринбург, ул. Мира, 50', '6612345678', 'Иванова И.И.', '+79994567890', 'sales@ceramic-online.ru', 7);

        -- Вставляем заказы
        INSERT INTO Orders (PartnerID, ManagerID, Status, TotalAmount, DiscountPercent, FinalAmount) VALUES 
        (1, 2, 'completed', 150000, 5, 142500),
        (2, 2, 'created', 75000, 10, 67500),
        (3, 2, 'completed', 200000, 7, 186000),
        (1, 2, 'in_production', 120000, 5, 114000);
        -- Типы продукции
            INSERT INTO ProductTypes (TypeName, Description) VALUES 
            ('Напольная плитка', 'Плитка для напольного покрытия'),
            ('Настенная плитка', 'Плитка для стен'),
            ('Декоративная плитка', 'Декоративные элементы'),
            ('Бордюры', 'Декоративные бордюры');

            -- Продукция
            INSERT INTO Products (ProductTypeID, Name, Description, MinimalPrice, PackageSize, Weight) VALUES 
            (1, 'Керамогранит Стандарт 30x30', 'Прочная напольная плитка серого цвета', 850.00, '10 шт/уп', 25.5),
            (1, 'Керамогранит Премиум 45x45', 'Премиальная напольная плитка с фактурой', 1200.00, '8 шт/уп', 30.2),
            (2, 'Кафель Белый Глянец 20x30', 'Белая настенная плитка глянцевая', 650.00, '15 шт/уп', 18.2),
            (2, 'Кафель Бежевый Матовый 25x40', 'Бежевая настенная плитка матовая', 720.00, '12 шт/уп', 20.1),
            (3, 'Мозаика Декоративная', 'Декоративные вставки из стекла', 1200.00, '5 шт/уп', 8.7),
            (3, 'Панно Керамическое', 'Художественное керамическое панно', 2500.00, '1 шт/уп', 15.3),
            (4, 'Бордюр Цветочный', 'Декоративный бордюр с цветочным орнаментом', 480.00, '8 шт/уп', 12.5);

            -- Материалы для аналитики
            INSERT INTO Materials (Name, Description, UnitPrice, QuantityInStock, MinQuantity, UnitOfMeasure) VALUES 
            ('Глина каолиновая', 'Основное сырье для производства', 150.00, 5000, 1000, 'кг'),
            ('Полевой шпат', 'Добавка для прочности', 80.00, 3000, 500, 'кг'),
            ('Кварцевый песок', 'Наполнитель', 45.00, 8000, 2000, 'кг'),
            ('Пигменты цветные', 'Красящие добавки', 320.00, 200, 50, 'кг'),
            ('Глазурь прозрачная', 'Покрытие для глянца', 180.00, 400, 100, 'л');";

                using (var command = new SQLiteCommand(sql, conn))
                {
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}