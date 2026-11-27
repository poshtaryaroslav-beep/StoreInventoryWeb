using System.ComponentModel.DataAnnotations;

namespace StoreInventoryWeb.Models
{
    public class ProductHistory
    {
        public int Id { get; set; }

        [Required]
        public string UserName { get; set; } = string.Empty;

        [Required]
        public string Action { get; set; } = string.Empty;

        [Required]
        public string ProductName { get; set; } = string.Empty;

        public string? Details { get; set; }

        public DateTime Date { get; set; }
    }
}