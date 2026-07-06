using System.ComponentModel.DataAnnotations;
using CampusMarket.Web.Models.Enums;

namespace CampusMarket.Web.Models
{
    /// <summary>
    /// 商品实体
    /// </summary>
    public class Product
    {
        public int Id { get; set; }

        /// <summary>
        /// 商品标题
        /// </summary>
        [Required(ErrorMessage = "商品标题是必填项")]
        [MaxLength(50, ErrorMessage = "商品标题最长50个字符")]
        [Display(Name = "商品标题")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 商品描述
        /// </summary>
        [Required(ErrorMessage = "商品描述是必填项")]
        [MaxLength(1000, ErrorMessage = "商品描述最长1000个字符")]
        [Display(Name = "商品描述")]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// 商品价格
        /// </summary>
        [Required(ErrorMessage = "价格是必填项")]
        [Range(0.01, double.MaxValue, ErrorMessage = "价格必须大于0")]
        [Display(Name = "商品价格")]
        public decimal Price { get; set; }

        /// <summary>
        /// 商品图片路径
        /// </summary>
        [MaxLength(255, ErrorMessage = "图片路径最长255个字符")]
        [Display(Name = "商品图片")]
        public string? ImageUrl { get; set; }

        /// <summary>
        /// 商品状态
        /// </summary>
        [Display(Name = "商品状态")]
        public ProductStatus Status { get; set; } = ProductStatus.OnSale;

        /// <summary>
        /// 所属分类ID
        /// </summary>
        [Display(Name = "商品分类")]
        public int CategoryId { get; set; }

        /// <summary>
        /// 卖家ID
        /// </summary>
        [Display(Name = "卖家")]
        public int SellerId { get; set; }

        /// <summary>
        /// 发布时间
        /// </summary>
        [Display(Name = "发布时间")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// 更新时间
        /// </summary>
        [Display(Name = "更新时间")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // ========== 导航属性 ==========

        /// <summary>
        /// 所属分类
        /// </summary>
        public Category Category { get; set; } = null!;

        /// <summary>
        /// 卖家
        /// </summary>
        public User Seller { get; set; } = null!;

        /// <summary>
        /// 关联的订单
        /// </summary>
        public ICollection<Order> Orders { get; set; } = new List<Order>();

        /// <summary>
        /// 关联的消息
        /// </summary>
        public ICollection<Message> Messages { get; set; } = new List<Message>();

        /// <summary>
        /// 关联的投诉
        /// </summary>
        public ICollection<Complaint> Complaints { get; set; } = new List<Complaint>();

        /// <summary>
        /// AI审核日志
        /// </summary>
        public ICollection<AiAuditLog> AiAuditLogs { get; set; } = new List<AiAuditLog>();
    }
}
