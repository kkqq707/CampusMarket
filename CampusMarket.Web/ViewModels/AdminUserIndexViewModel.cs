namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// 管理员用户管理索引视图模型
    /// </summary>
    public class AdminUserIndexViewModel
    {
        public List<AdminUserListItemViewModel> Users { get; set; } = new();
        public string? Keyword { get; set; }
    }
}
