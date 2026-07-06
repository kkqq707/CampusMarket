namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// 聊天消息视图模型（单条消息）
    /// </summary>
    public class ChatMessageViewModel
    {
        public int Id { get; set; }
        public int SenderId { get; set; }
        public string SenderName { get; set; } = string.Empty;
        public int ReceiverId { get; set; }
        public string ReceiverName { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool IsMine { get; set; }
        public bool IsRead { get; set; }
    }
}
