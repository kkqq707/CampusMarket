using Microsoft.AspNetCore.Http;

namespace CampusMarket.Web.Services
{
    /// <summary>
    /// 文件上传服务接口
    /// </summary>
    public interface IFileUploadService
    {
        /// <summary>
        /// 上传图片到指定文件夹
        /// </summary>
        /// <param name="file">上传的图片文件</param>
        /// <param name="folderName">文件夹名称，如 products、avatars、complaints</param>
        /// <returns>可访问的相对路径，如 /uploads/products/xxxx.jpg；文件为 null 时返回 null</returns>
        Task<string?> UploadImageAsync(IFormFile? file, string folderName);
    }
}
