using System.ComponentModel.DataAnnotations;

namespace CampusMarket.Web.Models
{
    /// <summary>
    /// 商品分类实体
    /// </summary>
    public class Category
    {
        public int Id { get; set; }

        /// <summary>
        /// 分类名称（唯一）
        /// </summary>
        [Required(ErrorMessage = "分类名称是必填项")]
        [MaxLength(50, ErrorMessage = "分类名称最长50个字符")]
        [Display(Name = "分类名称")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 分类描述
        /// </summary>
        [MaxLength(200, ErrorMessage = "分类描述最长200个字符")]
        [Display(Name = "分类描述")]
        public string? Description { get; set; }

        // ========== 导航属性 ==========

        /// <summary>
        /// 该分类下的商品
        /// </summary>
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
