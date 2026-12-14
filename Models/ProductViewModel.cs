namespace ProductManagement.Models
{
    public class ProductViewModel
    {
        public int ProductID { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public decimal UnitPrice { get; set; }

        public DateTime LastSupply { get; set; }

        public bool Discontinued { get; set; }

    }
}
