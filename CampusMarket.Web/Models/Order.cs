using System.ComponentModel.DataAnnotations;
using CampusMarket.Web.Models.Enums;

namespace CampusMarket.Web.Models
{
    /// <summary>
    /// 订单实体
    /// </summary>
    public class Order
    {
        public int Id { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        [Display(Name = "商品")]
        public int ProductId { get; set; }

        /// <summary>
        /// 买家ID
        /// </summary>
        [Display(Name = "买家")]
        public int BuyerId { get; set; }

        /// <summary>
        /// 卖家ID
        /// </summary>
        [Display(Name = "卖家")]
        public int SellerId { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        [Display(Name = "订单状态")]
        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        /// <summary>
        /// 交易金额
        /// </summary>
        [Required(ErrorMessage = "金额是必填项")]
        [Range(0.01, double.MaxValue, ErrorMessage = "金额必须大于0")]
        [Display(Name = "交易金额")]
        public decimal Price { get; set; }

        /// <summary>
        /// 下单时间
        /// </summary>
        [Display(Name = "下单时间")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// 付款时间
        /// </summary>
        [Display(Name = "付款时间")]
        public DateTime? PaidAt { get; set; }

        /// <summary>
        /// 发货时间
        /// </summary>
        [Display(Name = "发货时间")]
        public DateTime? ShippedAt { get; set; }

        /// <summary>
        /// 完成时间
        /// </summary>
        [Display(Name = "完成时间")]
        public DateTime? CompletedAt { get; set; }

        /// <summary>
        /// 取消时间
        /// </summary>
        [Display(Name = "取消时间")]
        public DateTime? CancelledAt { get; set; }

        // ========== 导航属性 ==========

        /// <summary>
        /// 关联商品
        /// </summary>
        public Product Product { get; set; } = null!;

        /// <summary>
        /// 买家
        /// </summary>
        public User Buyer { get; set; } = null!;

        /// <summary>
        /// 卖家
        /// </summary>
        public User Seller { get; set; } = null!;

        /// <summary>
        /// 评价
        /// </summary>
        public ICollection<Review> Reviews { get; set; } = new List<Review>();

        /// <summary>
        /// 投诉
        /// </summary>
        public ICollection<Complaint> Complaints { get; set; } = new List<Complaint>();
    }
}
