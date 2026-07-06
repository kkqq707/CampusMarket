namespace CampusMarket.Web.Models.Enums
{
    /// <summary>
    /// 投诉状态
    /// </summary>
    public enum ComplaintStatus
    {
        /// <summary>
        /// 待处理
        /// </summary>
        Pending = 0,

        /// <summary>
        /// 处理中
        /// </summary>
        Processing = 1,

        /// <summary>
        /// 已解决
        /// </summary>
        Resolved = 2,

        /// <summary>
        /// 已驳回
        /// </summary>
        Rejected = 3
    }
}
