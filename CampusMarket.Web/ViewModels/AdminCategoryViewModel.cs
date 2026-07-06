namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// 管理员分类视图模型
    /// </summary>
    public class AdminCategoryViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int ProductCount { get; set; }
    }
}
