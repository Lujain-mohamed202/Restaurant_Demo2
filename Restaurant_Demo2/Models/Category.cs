using System.ComponentModel.DataAnnotations;

namespace Restaurant_Demo2.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }

        public List<MenuItem> MenuItems { get; set; }

    }
}
