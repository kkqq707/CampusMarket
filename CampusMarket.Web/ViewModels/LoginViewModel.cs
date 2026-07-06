using System.ComponentModel.DataAnnotations;

namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// 用户登录视图模型
    /// </summary>
    public class LoginViewModel
    {
        /// <summary>
        /// 学号或用户名
        /// </summary>
        [Required(ErrorMessage = "账号是必填项")]
        [Display(Name = "学号或用户名")]
        public string Account { get; set; } = string.Empty;

        /// <summary>
        /// 密码
        /// </summary>
        [Required(ErrorMessage = "密码是必填项")]
        [DataType(DataType.Password)]
        [Display(Name = "密码")]
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// 记住我
        /// </summary>
        [Display(Name = "记住我")]
        public bool RememberMe { get; set; } = false;
    }
}
