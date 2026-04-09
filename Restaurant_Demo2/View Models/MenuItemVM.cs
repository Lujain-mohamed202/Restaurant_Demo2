using Restaurant_Demo2.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Restaurant_Demo2.View_Models
{
    public class MenuItemVM
    {
        public int MenuItemId { get; set; }
        public string MenuItemName { get; set; }
        public int Price { get; set; }

       
        public int CategoryId { get; set; }
        public List<Category> Categories { get; set; }
    }
}
