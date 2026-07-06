namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// 消息列表视图模型
    /// </summary>
    public class MessageIndexViewModel
    {
        /// <summary>
        /// 聊天会话列表
        /// </summary>
        public List<ChatSessionViewModel> Sessions { get; set; } = new();
    }
}
