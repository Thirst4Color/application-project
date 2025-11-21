namespace MosaicIS.Core.Models
{
    public class Product
    {
        public int ProductID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal MinimalPrice { get; set; }
        public string ProductType { get; set; }
    }
}