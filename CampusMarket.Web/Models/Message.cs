using System.ComponentModel.DataAnnotations;

namespace CampusMarket.Web.Models
{
    /// <summary>
    /// 私信消息实体
    /// </summary>
    public class Message
    {
        public int Id { get; set; }

        /// <summary>
        /// 发送者ID
        /// </summary>
        [Display(Name = "发送者")]
        public int SenderId { get; set; }

        /// <summary>
        /// 接收者ID
        /// </summary>
        [Display(Name = "接收者")]
        public int ReceiverId { get; set; }

        /// <summary>
        /// 关联商品ID（可为空）
        /// </summary>
        [Display(Name = "关联商品")]
        public int? ProductId { get; set; }

        /// <summary>
        /// 消息内容
        /// </summary>
        [Required(ErrorMessage = "消息内容不能为空")]
        [MaxLength(500, ErrorMessage = "消息内容最长500个字符")]
        [Display(Name = "消息内容")]
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// 发送时间
        /// </summary>
        [Display(Name = "发送时间")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// 是否已读
        /// </summary>
        [Display(Name = "是否已读")]
        public bool IsRead { get; set; } = false;

        // ========== 导航属性 ==========

        /// <summary>
        /// 发送者
        /// </summary>
        public User Sender { get; set; } = null!;

        /// <summary>
        /// 接收者
        /// </summary>
        public User Receiver { get; set; } = null!;

        /// <summary>
        /// 关联商品
        /// </summary>
        public Product? Product { get; set; }
    }
}
