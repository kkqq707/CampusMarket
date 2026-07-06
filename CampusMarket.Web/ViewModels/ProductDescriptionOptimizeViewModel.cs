using System.ComponentModel.DataAnnotations;

namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// AI 描述优化请求视图模型
    /// </summary>
    public class ProductDescriptionOptimizeViewModel
    {
        /// <summary>
        /// 商品标题（建议填写以获得更好的优化效果）
        /// </summary>
        [Display(Name = "商品标题")]
        public string? Title { get; set; }

        /// <summary>
        /// 商品分类ID（可为 0）
        /// </summary>
        [Display(Name = "商品分类")]
        public int CategoryId { get; set; }

        /// <summary>
        /// 商品价格
        /// </summary>
        [Display(Name = "商品价格")]
        public decimal Price { get; set; }

        /// <summary>
        /// 当前商品描述（可为空）
        /// </summary>
        [Display(Name = "商品描述")]
        public string? Description { get; set; }
    }
}
