using CampusMarket.Web.Models.Enums;

namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// 管理员商品管理索引视图模型
    /// </summary>
    public class AdminProductIndexViewModel
    {
        public List<AdminProductListItemViewModel> Products { get; set; } = new();
        public string? Keyword { get; set; }
        public ProductStatus? Status { get; set; }
    }
}
