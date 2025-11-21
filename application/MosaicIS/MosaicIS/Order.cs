using System;
using System.Collections.Generic;
using System.Linq;

namespace MosaicIS.Core.Models
{
    public class Order
    {
        public int OrderID { get; set; }
        public int PartnerID { get; set; }
        public int ManagerID { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal FinalAmount { get; set; }
        public decimal PrepaymentAmount { get; set; }
        public DateTime? PrepaymentDate { get; set; }
        public DateTime? FullPaymentDate { get; set; }
        public DateTime? ProductionStartDate { get; set; }
        public DateTime? CompletionDate { get; set; }
        public string DeliveryType { get; set; }
        public string DeliveryAddress { get; set; }
        public string CancellationReason { get; set; }

        // Дополнительные свойства для отображения
        public string PartnerName { get; set; }
        public string ManagerName { get; set; }

        private static readonly Dictionary<string, string> StatusMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["created"] = "Создана",
            ["pending"] = "В обработке",
            ["approved"] = "Подтверждена",
            ["prepaid"] = "Предоплата",
            ["in_production"] = "В производстве",
            ["ready"] = "Готово",
            ["shipped"] = "Отгружено",
            ["completed"] = "Завершено",
            ["cancelled"] = "Отменено"
        };

        // Свойство для красивого отображения статуса
        public string StatusDisplay
        {
            get
            {
                return StatusMappings.TryGetValue(Status, out string displayValue)
                    ? displayValue
                    : Status;
            }
        }
    }
}