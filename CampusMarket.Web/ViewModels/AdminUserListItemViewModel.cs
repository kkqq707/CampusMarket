using CampusMarket.Web.Models.Enums;

namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// 管理员用户列表项视图模型
    /// </summary>
    public class AdminUserListItemViewModel
    {
        public int Id { get; set; }
        public string StudentNo { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string RealName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsBlocked { get; set; }
        public int ProductCount { get; set; }
        public int ComplaintReceivedCount { get; set; }
    }
}
