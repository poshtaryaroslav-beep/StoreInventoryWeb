using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace StoreInventoryWeb.Models
{
    public class Product
    {
        public int ProductID { get; set; }

        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Precision(10, 2)]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Кількість товару не може бути від'ємною.")]
        public int Quantity { get; set; }

        public int CategoryID { get; set; }

        public Category? Category { get; set; }
    }
}
