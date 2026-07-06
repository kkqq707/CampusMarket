using Microsoft.AspNetCore.Http;

namespace CampusMarket.Web.Services
{
    /// <summary>
    /// 文件上传服务实现
    /// </summary>
    public class FileUploadService : IFileUploadService
    {
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<FileUploadService> _logger;

        /// <summary>
        /// 允许的图片扩展名
        /// </summary>
        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".webp"
        };

        /// <summary>
        /// 最大文件大小：5MB
        /// </summary>
        private const long MaxFileSize = 5 * 1024 * 1024;

        public FileUploadService(IWebHostEnvironment env, ILogger<FileUploadService> logger)
        {
            _env = env;
            _logger = logger;
        }

        /// <inheritdoc />
        public async Task<string?> UploadImageAsync(IFormFile? file, string folderName)
        {
            // 图片为空时返回 null
            if (file == null || file.Length == 0)
            {
                return null;
            }

            // 检查文件扩展名
            var extension = Path.GetExtension(file.FileName);
            if (string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension))
            {
                throw new InvalidOperationException($"不支持的文件格式：{extension}。仅支持 jpg、jpeg、png、webp 格式。");
            }

            // 检查文件大小
            if (file.Length > MaxFileSize)
            {
                throw new InvalidOperationException($"文件大小超过限制。最大允许 5MB，当前文件大小 {file.Length / 1024.0 / 1024.0:F2}MB。");
            }

            // 使用 Guid 生成唯一文件名
            var fileName = $"{Guid.NewGuid()}{extension.ToLowerInvariant()}";

            // 构建上传目录：wwwroot/uploads/{folderName}
            var uploadDir = Path.Combine(_env.WebRootPath, "uploads", folderName);

            // 如果目录不存在，自动创建
            if (!Directory.Exists(uploadDir))
            {
                Directory.CreateDirectory(uploadDir);
            }

            // 完整文件路径
            var filePath = Path.Combine(uploadDir, fileName);

            // 保存文件
            await using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            _logger.LogInformation("图片上传成功：{FilePath}", filePath);

            // 返回可访问的相对路径
            return $"/uploads/{folderName}/{fileName}";
        }
    }
}
