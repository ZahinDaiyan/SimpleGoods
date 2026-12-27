namespace SimpleGoodsView.Models
{
    public class CartViewModel
    {
        public List<CartItemViewModel> Items { get; set; } = new();
        public decimal TotalAmountUsd => Items.Sum(i => i.LineTotal);
        public decimal? UsdToBdtRate { get; set; }
        public decimal? TotalAmountBdt => UsdToBdtRate.HasValue ? TotalAmountUsd * UsdToBdtRate.Value : null;
    }
}