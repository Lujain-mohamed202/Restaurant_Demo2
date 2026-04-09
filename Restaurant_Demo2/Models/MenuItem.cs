using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Restaurant_Demo2.Models
{
    public class MenuItem
    {
        [Key]
        public int MenuItemId { get; set; }
        public string MenuItemName { get; set; }
        public int Price { get; set; }

        [ForeignKey("CategoryId")]
        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public List<Order>Orders { get; set; }
    }
}
