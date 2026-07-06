using System.ComponentModel.DataAnnotations;
using CampusMarket.Web.Models.Enums;

namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// 管理员投诉处理视图模型
    /// </summary>
    public class AdminComplaintHandleViewModel
    {
        public int Id { get; set; }
        public ComplaintStatus Status { get; set; }

        [MaxLength(1000, ErrorMessage = "管理员回复不能超过 1000 个字符。")]
        public string? AdminReply { get; set; }
    }
}
