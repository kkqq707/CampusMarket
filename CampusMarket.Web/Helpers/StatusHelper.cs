using CampusMarket.Web.Models.Enums;

namespace CampusMarket.Web.Helpers
{
    /// <summary>
    /// 状态显示辅助方法
    /// </summary>
    public static class StatusHelper
    {
        /// <summary>
        /// 获取订单状态中文文本
        /// </summary>
        public static string GetOrderStatusText(OrderStatus status)
        {
            return status switch
            {
                OrderStatus.Pending => "待付款",
                OrderStatus.Paid => "已付款",
                OrderStatus.Shipped => "已交付",
                OrderStatus.Completed => "已完成",
                OrderStatus.Cancelled => "已取消",
                _ => "未知"
            };
        }

        /// <summary>
        /// 获取订单状态 Badge CSS 类名
        /// </summary>
        public static string GetOrderStatusBadgeClass(OrderStatus status)
        {
            return status switch
            {
                OrderStatus.Pending => "bg-warning",
                OrderStatus.Paid => "bg-primary",
                OrderStatus.Shipped => "bg-info",
                OrderStatus.Completed => "bg-success",
                OrderStatus.Cancelled => "bg-secondary",
                _ => "bg-secondary"
            };
        }

        /// <summary>
        /// 获取商品状态中文文本
        /// </summary>
        public static string GetProductStatusText(ProductStatus status)
        {
            return status switch
            {
                ProductStatus.OnSale => "在售",
                ProductStatus.Sold => "已售出",
                ProductStatus.OffShelf => "已下架",
                _ => "未知"
            };
        }

        /// <summary>
        /// 获取商品状态 Badge CSS 类名
        /// </summary>
        public static string GetProductStatusBadgeClass(ProductStatus status)
        {
            return status switch
            {
                ProductStatus.OnSale => "bg-success",
                ProductStatus.Sold => "bg-danger",
                ProductStatus.OffShelf => "bg-secondary",
                _ => "bg-secondary"
            };
        }

        /// <summary>
        /// 获取投诉状态中文文本
        /// </summary>
        public static string GetComplaintStatusText(ComplaintStatus status)
        {
            return status switch
            {
                ComplaintStatus.Pending => "待处理",
                ComplaintStatus.Processing => "处理中",
                ComplaintStatus.Resolved => "已解决",
                ComplaintStatus.Rejected => "已驳回",
                _ => "未知"
            };
        }

        /// <summary>
        /// 获取投诉状态 Badge CSS 类名
        /// </summary>
        public static string GetComplaintStatusBadgeClass(ComplaintStatus status)
        {
            return status switch
            {
                ComplaintStatus.Pending => "bg-warning",
                ComplaintStatus.Processing => "bg-primary",
                ComplaintStatus.Resolved => "bg-success",
                ComplaintStatus.Rejected => "bg-secondary",
                _ => "bg-secondary"
            };
        }

        /// <summary>
        /// 获取用户角色中文文本
        /// </summary>
        public static string GetUserRoleText(UserRole role)
        {
            return role switch
            {
                UserRole.Admin => "管理员",
                UserRole.User => "普通用户",
                _ => "未知"
            };
        }

        /// <summary>
        /// 获取用户角色 Badge CSS 类名
        /// </summary>
        public static string GetUserRoleBadgeClass(UserRole role)
        {
            return role switch
            {
                UserRole.Admin => "bg-danger",
                UserRole.User => "bg-secondary",
                _ => "bg-secondary"
            };
        }

        /// <summary>
        /// 获取风险等级 Badge CSS 类名
        /// </summary>
        public static string GetRiskLevelBadgeClass(string riskLevel)
        {
            return riskLevel switch
            {
                "Low" => "bg-success",
                "Medium" => "bg-warning",
                "High" => "bg-danger",
                _ => "bg-secondary"
            };
        }

        /// <summary>
        /// 获取风险等级中文文本
        /// </summary>
        public static string GetRiskLevelText(string riskLevel)
        {
            return riskLevel switch
            {
                "Low" => "低风险",
                "Medium" => "中风险",
                "High" => "高风险",
                _ => "未知"
            };
        }
    }
}
