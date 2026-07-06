using System.ComponentModel.DataAnnotations;

namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// 用户注册视图模型
    /// </summary>
    public class RegisterViewModel
    {
        /// <summary>
        /// 学号
        /// </summary>
        [Required(ErrorMessage = "学号是必填项")]
        [MaxLength(30, ErrorMessage = "学号最长30个字符")]
        [Display(Name = "学号")]
        public string StudentNo { get; set; } = string.Empty;

        /// <summary>
        /// 用户名
        /// </summary>
        [Required(ErrorMessage = "用户名是必填项")]
        [MaxLength(50, ErrorMessage = "用户名最长50个字符")]
        [Display(Name = "用户名")]
        public string UserName { get; set; } = string.Empty;

        /// <summary>
        /// 真实姓名
        /// </summary>
        [Required(ErrorMessage = "真实姓名是必填项")]
        [MaxLength(50, ErrorMessage = "真实姓名最长50个字符")]
        [Display(Name = "真实姓名")]
        public string RealName { get; set; } = string.Empty;

        /// <summary>
        /// 手机号
        /// </summary>
        [Required(ErrorMessage = "手机号是必填项")]
        [MaxLength(20, ErrorMessage = "手机号最长20个字符")]
        [RegularExpression(@"^1\d{10}$", ErrorMessage = "请输入正确的11位手机号")]
        [Display(Name = "手机号")]
        public string Phone { get; set; } = string.Empty;

        /// <summary>
        /// 密码
        /// </summary>
        [Required(ErrorMessage = "密码是必填项")]
        [MinLength(6, ErrorMessage = "密码至少6个字符")]
        [DataType(DataType.Password)]
        [Display(Name = "密码")]
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// 确认密码
        /// </summary>
        [Required(ErrorMessage = "确认密码是必填项")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "两次输入的密码不一致")]
        [Display(Name = "确认密码")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
