using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Restaurant_Demo2.Models
{
    public class Order
    {
        [Key] 
        public int OrderId { get; set; }
        public int Quantity { get; set; }
        public DateTime OrderDate { get; set; }

        [ForeignKey("MenuItemId")]
        public int MenuItemId { get; set; }
        public MenuItem MenuItem { get; set; }
    }
}
