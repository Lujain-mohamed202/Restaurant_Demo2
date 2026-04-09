using Restaurant_Demo2.Models;

namespace Restaurant_Demo2.View_Models
{
    public class OrderVM
    {
        public int OrderId { get; set; }
        public int Quantity { get; set; }

        public int MenuItemId { get; set; }

        public List<MenuItem> MenuItems { get; set; }
        
    }
}