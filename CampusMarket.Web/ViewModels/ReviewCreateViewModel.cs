using System.ComponentModel.DataAnnotations;

namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// 创建评价视图模型
    /// </summary>
    public class ReviewCreateViewModel
    {
        [Required(ErrorMessage = "订单编号是必填项")]
        [Display(Name = "订单编号")]
        public int OrderId { get; set; }

        [Required(ErrorMessage = "被评价人是必填项")]
        [Display(Name = "被评价人")]
        public int TargetUserId { get; set; }

        [Display(Name = "被评价人")]
        public string TargetUserName { get; set; } = string.Empty;

        [Display(Name = "商品名称")]
        public string ProductTitle { get; set; } = string.Empty;

        [Required(ErrorMessage = "评分是必填项")]
        [Range(1, 5, ErrorMessage = "评分必须在1到5之间")]
        [Display(Name = "评分")]
        public int Rating { get; set; } = 5;

        [Required(ErrorMessage = "评价内容不能为空")]
        [StringLength(500, MinimumLength = 5, ErrorMessage = "评价内容长度为5-500个字符")]
        [Display(Name = "评价内容")]
        public string Content { get; set; } = string.Empty;
    }
}
