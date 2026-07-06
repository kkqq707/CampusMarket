namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// 评价列表项视图模型
    /// </summary>
    public class ReviewItemViewModel
    {
        public int Id { get; set; }
        public int ReviewerId { get; set; }
        public string ReviewerName { get; set; } = string.Empty;
        public int TargetUserId { get; set; }
        public string TargetUserName { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string? ProductTitle { get; set; }
    }
}
