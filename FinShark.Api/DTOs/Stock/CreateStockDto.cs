using System.ComponentModel.DataAnnotations;

namespace FinShark.Api.DTOs.Stock
{
    public class CreateStockDto
    {
        [Required]
        [MinLength(10)]
        public string Symbol { get; set; }
        [Required]
        public string CompanyName { get; set; }
        [Required]
        [Range(0.001, 10000)]
        public decimal Purchase { get; set; }
        [Required]
        [Range(0.001, 10000)]

        public decimal LastDiv { get; set; }
        [Required]
        public string Industry { get; set; }
        [Required]
        [Range(0, double.MaxValue)]
        public long MarketCap { get; set; }

    }
}
