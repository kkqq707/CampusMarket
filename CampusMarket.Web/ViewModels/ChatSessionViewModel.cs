namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// 聊天会话视图模型（消息列表中的每个会话）
    /// </summary>
    public class ChatSessionViewModel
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
        /// 最近一条消息内容
        /// </summary>
        public string? LastMessage { get; set; }

        /// <summary>
        /// 最近消息时间
        /// </summary>
        public DateTime LastMessageTime { get; set; }

        /// <summary>
        /// 未读数量
        /// </summary>
        public int UnreadCount { get; set; }
    }
}
