using System;
using System.Collections.Generic;

namespace MosaicIS.Tests.TestModels
{
    public class TestPartner
    {
        public int PartnerID { get; set; }
        public string CompanyName { get; set; }
        public string LegalAddress { get; set; }
        public string INN { get; set; }
        public string DirectorName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int Rating { get; set; }
    }

    public class TestOrder
    {
        public int OrderID { get; set; }
        public string Status { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal FinalAmount { get; set; }

        private static readonly Dictionary<string, string> StatusDisplayMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["created"] = "Создана",
            ["pending"] = "В обработке",
            ["completed"] = "Завершено"
        };

        public string StatusDisplay
        {
            get
            {
                return StatusDisplayMap.TryGetValue(Status, out string displayValue)
                    ? displayValue
                    : Status;
            }
        }
    }

    public class TestOrderStatistics
    {
        public int TotalOrders { get; set; }
        public int PendingOrders { get; set; }
        public int CompletedOrders { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}