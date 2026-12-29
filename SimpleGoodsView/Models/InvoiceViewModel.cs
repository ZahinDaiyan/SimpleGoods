using System.ComponentModel.DataAnnotations;
using SimpleGoodsBLL.DTOs.Sales;

namespace SimpleGoodsView.Models
{
    public class InvoiceViewModel
    {
        [Required]
        public SaleResponseDto Sale { get; set; } = new();
        public decimal? UsdToBdtRate { get; set; }
        public decimal? TotalAmountBdt => UsdToBdtRate.HasValue ? Sale.TotalAmount * UsdToBdtRate.Value : null;
    }
}