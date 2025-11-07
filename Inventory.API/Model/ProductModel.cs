using System.ComponentModel.DataAnnotations;

namespace Inventory.API.Model
{
    public class ProductModel
    {
        //[Required(ErrorMessage = "ProductID is required")]
        public int ProductID { get; set; }
        public required string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
