using System.ComponentModel.DataAnnotations;

namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// 管理员分类编辑视图模型
    /// </summary>
    public class AdminCategoryEditViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "分类名称不能为空。")]
        [Display(Name = "分类名称")]
        [MaxLength(50, ErrorMessage = "分类名称不能超过 50 个字符。")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "分类描述")]
        [MaxLength(200, ErrorMessage = "分类描述不能超过 200 个字符。")]
        public string? Description { get; set; }
    }
}
