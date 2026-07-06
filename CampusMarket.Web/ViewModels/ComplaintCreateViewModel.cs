using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// 创建投诉视图模型
    /// </summary>
    public class ComplaintCreateViewModel
    {
        [Required(ErrorMessage = "被投诉人是必填项")]
        [Display(Name = "被投诉人")]
        public int TargetUserId { get; set; }

        [Display(Name = "被投诉人")]
        public string? TargetUserName { get; set; }

        [Display(Name = "关联商品")]
        public int? ProductId { get; set; }

        [Display(Name = "商品名称")]
        public string? ProductTitle { get; set; }

        [Display(Name = "关联订单")]
        public int? OrderId { get; set; }

        [Required(ErrorMessage = "投诉理由是必填项")]
        [StringLength(1000, MinimumLength = 10, ErrorMessage = "投诉理由长度为10-1000个字符")]
        [Display(Name = "投诉理由")]
        public string Reason { get; set; } = string.Empty;

        [Display(Name = "证据图片")]
        public IFormFile? EvidenceFile { get; set; }
    }
}
