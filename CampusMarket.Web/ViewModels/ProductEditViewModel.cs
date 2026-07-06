using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using CampusMarket.Web.Models.Enums;

namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// 商品编辑视图模型
    /// </summary>
    public class ProductEditViewModel
    {
        /// <summary>
        /// 商品ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 商品标题
        /// </summary>
        [Required(ErrorMessage = "商品标题是必填项")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "商品标题长度应在 2 到 50 个字符之间")]
        [Display(Name = "商品标题")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 商品描述
        /// </summary>
        [Required(ErrorMessage = "商品描述是必填项")]
        [StringLength(1000, MinimumLength = 10, ErrorMessage = "商品描述长度应在 10 到 1000 个字符之间")]
        [Display(Name = "商品描述")]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// 商品价格
        /// </summary>
        [Required(ErrorMessage = "商品价格是必填项")]
        [Range(0.01, 999999, ErrorMessage = "商品价格范围应在 0.01 到 999999 之间")]
        [Display(Name = "商品价格")]
        public decimal Price { get; set; }

        /// <summary>
        /// 商品分类
        /// </summary>
        [Required(ErrorMessage = "商品分类是必填项")]
        [Display(Name = "商品分类")]
        public int CategoryId { get; set; }

        /// <summary>
        /// 商品图片
        /// </summary>
        [Display(Name = "商品图片")]
        public IFormFile? ImageFile { get; set; }

        /// <summary>
        /// 现有图片路径
        /// </summary>
        public string? ExistingImageUrl { get; set; }

        /// <summary>
        /// 商品状态
        /// </summary>
        public ProductStatus Status { get; set; }
    }
}
