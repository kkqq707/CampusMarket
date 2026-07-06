using CampusMarket.Web.Models;

namespace CampusMarket.Web.ViewModels
{
    /// <summary>
    /// 商品列表视图模型
    /// </summary>
    public class ProductListViewModel
    {
        /// <summary>
        /// 商品列表
        /// </summary>
        public List<Product> Products { get; set; } = new();

        /// <summary>
        /// 分类列表（用于筛选下拉）
        /// </summary>
        public List<Category> Categories { get; set; } = new();

        /// <summary>
        /// 搜索关键词
        /// </summary>
        public string? Keyword { get; set; }

        /// <summary>
        /// 筛选分类ID
        /// </summary>
        public int? CategoryId { get; set; }

        /// <summary>
        /// 排序方式
        /// </summary>
        public string? Sort { get; set; }

        /// <summary>
        /// 当前页码，默认 1
        /// </summary>
        public int Page { get; set; } = 1;

        /// <summary>
        /// 每页条数，默认 8
        /// </summary>
        public int PageSize { get; set; } = 8;

        /// <summary>
        /// 总记录数
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// 总页数，根据 TotalCount 和 PageSize 计算
        /// </summary>
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    }
}
