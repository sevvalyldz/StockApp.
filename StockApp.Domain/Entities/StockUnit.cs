namespace StockApp.Domain.Entities
{
    public class StockUnit
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public string? PaperRange { get; set; }
        public string? PurchaseCurrency { get; set; }
        public decimal? PurchasePrice { get; set; }
        public string? QuantityUnit { get; set; }
        public string? SaleCurrency { get; set; }
        public decimal? SalePrice { get; set; }

       
        public int? StockTypeId { get; set; }
        public StockType? StockType { get; set; }

        public string? Type { get; set; }
        public string? Description { get; set; }
    }
}