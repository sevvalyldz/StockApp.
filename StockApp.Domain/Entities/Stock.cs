namespace StockApp.Domain.Entities
{
    public class Stock
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public decimal? Price { get; set; }
        public int Quantity { get; set; }
        public string? ShelfInfo { get; set; }
        public string? CabinetInfo { get; set; }
        public int? CriticalQuantity { get; set; }

     
        public int? StockTypeId { get; set; }
        public StockType? StockType { get; set; }

        public int? StockUnitId { get; set; }
        public StockUnit? StockUnit { get; set; }

        public bool IsActive { get; set; } = true;
    }
}