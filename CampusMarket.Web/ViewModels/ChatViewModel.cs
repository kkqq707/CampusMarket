namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// 聊天页面视图模型
    /// </summary>
    public class ChatViewModel
    {
        /// <summary>
        /// 对方用户ID
        /// </summary>
        public int OtherUserId { get; set; }

        /// <summary>
        /// 对方用户名
        /// </summary>
        public string OtherUserName { get; set; } = string.Empty;

        /// <summary>
        /// 关联商品ID
        /// </summary>
        public int? ProductId { get; set; }

        /// <summary>
        /// 关联商品标题
        /// </summary>
        public string? ProductTitle { get; set; }

        /// <summary>
        /// 关联商品图片
        /// </summary>
        public string? ProductImageUrl { get; set; }

        /// <summary>
        /// 关联商品价格
        /// </summary>
        public decimal? ProductPrice { get; set; }

        /// <summary>
        /// 聊天消息列表
        /// </summary>
        public List<ChatMessageViewModel> Messages { get; set; } = new();

        /// <summary>
        /// 发送消息表单
        /// </summary>
        public MessageSendViewModel SendMessage { get; set; } = new();
    }
}
