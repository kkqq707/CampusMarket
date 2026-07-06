using System.ComponentModel.DataAnnotations;
using CampusMarket.Web.Models.Enums;

namespace CampusMarket.Web.Models
{
    /// <summary>
    /// 用户实体
    /// </summary>
    public class User
    {
        public int Id { get; set; }

        /// <summary>
        /// 学号，唯一
        /// </summary>
        [Required(ErrorMessage = "学号是必填项")]
        [MaxLength(30, ErrorMessage = "学号最长30个字符")]
        public string StudentNo { get; set; } = string.Empty;

        /// <summary>
        /// 用户名（显示名称）
        /// </summary>
        [Required(ErrorMessage = "用户名是必填项")]
        [MaxLength(50, ErrorMessage = "用户名最长50个字符")]
        [Display(Name = "用户名")]
        public string UserName { get; set; } = string.Empty;

        /// <summary>
        /// 密码哈希
        /// </summary>
        [Required(ErrorMessage = "密码是必填项")]
        public string PasswordHash { get; set; } = string.Empty;

        /// <summary>
        /// 真实姓名
        /// </summary>
        [MaxLength(50, ErrorMessage = "真实姓名最长50个字符")]
        [Display(Name = "真实姓名")]
        public string? RealName { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        [MaxLength(20, ErrorMessage = "手机号最长20个字符")]
        [Display(Name = "手机号")]
        public string? Phone { get; set; }

        /// <summary>
        /// 头像路径
        /// </summary>
        [MaxLength(255, ErrorMessage = "头像路径最长255个字符")]
        public string? AvatarUrl { get; set; }

        /// <summary>
        /// 用户角色
        /// </summary>
        public UserRole Role { get; set; } = UserRole.User;

        /// <summary>
        /// 注册时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// 是否被封禁
        /// </summary>
        public bool IsBlocked { get; set; } = false;

        // ========== 导航属性 ==========

        /// <summary>
        /// 发布的商品
        /// </summary>
        public ICollection<Product> Products { get; set; } = new List<Product>();

        /// <summary>
        /// 作为买家的订单
        /// </summary>
        public ICollection<Order> BuyerOrders { get; set; } = new List<Order>();

        /// <summary>
        /// 作为卖家的订单
        /// </summary>
        public ICollection<Order> SellerOrders { get; set; } = new List<Order>();

        /// <summary>
        /// 发送的消息
        /// </summary>
        public ICollection<Message> SentMessages { get; set; } = new List<Message>();

        /// <summary>
        /// 收到的消息
        /// </summary>
        public ICollection<Message> ReceivedMessages { get; set; } = new List<Message>();

        /// <summary>
        /// 给出的评价
        /// </summary>
        public ICollection<Review> GivenReviews { get; set; } = new List<Review>();

        /// <summary>
        /// 收到的评价
        /// </summary>
        public ICollection<Review> ReceivedReviews { get; set; } = new List<Review>();

        /// <summary>
        /// 发起的投诉
        /// </summary>
        public ICollection<Complaint> ComplaintsMade { get; set; } = new List<Complaint>();

        /// <summary>
        /// 被投诉的记录
        /// </summary>
        public ICollection<Complaint> ComplaintsReceived { get; set; } = new List<Complaint>();

        /// <summary>
        /// AI 审核日志
        /// </summary>
        public ICollection<AiAuditLog> AiAuditLogs { get; set; } = new List<AiAuditLog>();
    }
}
