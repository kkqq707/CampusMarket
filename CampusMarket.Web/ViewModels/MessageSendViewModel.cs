using System.ComponentModel.DataAnnotations;

namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// 发送消息视图模型
    /// </summary>
    public class MessageSendViewModel
    {
        /// <summary>
        /// 接收者ID
        /// </summary>
        [Required(ErrorMessage = "接收人是必填项")]
        [Display(Name = "接收人")]
        public int ReceiverId { get; set; }

        /// <summary>
        /// 关联商品ID
        /// </summary>
        [Display(Name = "关联商品")]
        public int? ProductId { get; set; }

        /// <summary>
        /// 消息内容
        /// </summary>
        [Required(ErrorMessage = "消息内容不能为空")]
        [StringLength(500, MinimumLength = 1, ErrorMessage = "消息内容长度应在 1 到 500 个字符之间")]
        [Display(Name = "消息内容")]
        public string Content { get; set; } = string.Empty;
    }
}
