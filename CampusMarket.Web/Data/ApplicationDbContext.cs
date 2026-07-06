using Microsoft.EntityFrameworkCore;
using CampusMarket.Web.Models;
using CampusMarket.Web.Models.Enums;

namespace CampusMarket.Web.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // ========== DbSet 集合 ==========
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<Message> Messages { get; set; } = null!;
        public DbSet<Review> Reviews { get; set; } = null!;
        public DbSet<Complaint> Complaints { get; set; } = null!;
        public DbSet<AiAuditLog> AiAuditLogs { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User 配置
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.StudentNo).IsUnique();
                entity.Property(u => u.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            // Category 配置
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasIndex(c => c.Name).IsUnique();
            });

            // Product 配置
            modelBuilder.Entity<Product>(entity =>
            {
                entity.Property(p => p.Price).HasColumnType("decimal(18,2)");
                entity.Property(p => p.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(p => p.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

                // 普通索引
                entity.HasIndex(p => p.Title);
                entity.HasIndex(p => p.CategoryId);
                entity.HasIndex(p => p.Status);

                // Product -> Category (Restrict 删除)
                entity.HasOne(p => p.Category)
                    .WithMany(c => c.Products)
                    .HasForeignKey(p => p.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Product -> User (Seller) (Restrict 删除)
                entity.HasOne(p => p.Seller)
                    .WithMany(u => u.Products)
                    .HasForeignKey(p => p.SellerId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ================================================================
            // Order 配置
            // ================================================================
            modelBuilder.Entity<Order>(entity =>
            {
                entity.Property(o => o.Price).HasColumnType("decimal(18,2)");
                entity.Property(o => o.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

                // 普通索引
                entity.HasIndex(o => o.ProductId);
                entity.HasIndex(o => o.BuyerId);
                entity.HasIndex(o => o.SellerId);
                entity.HasIndex(o => o.Status);

                // Order -> Product (Restrict)
                entity.HasOne(o => o.Product)
                    .WithMany(p => p.Orders)
                    .HasForeignKey(o => o.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Order -> User (Buyer) (NoAction 避免级联循环)
                entity.HasOne(o => o.Buyer)
                    .WithMany(u => u.BuyerOrders)
                    .HasForeignKey(o => o.BuyerId)
                    .OnDelete(DeleteBehavior.NoAction);

                // Order -> User (Seller) (NoAction)
                entity.HasOne(o => o.Seller)
                    .WithMany(u => u.SellerOrders)
                    .HasForeignKey(o => o.SellerId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            // ================================================================
            // Message 配置
            // ================================================================
            modelBuilder.Entity<Message>(entity =>
            {
                entity.Property(m => m.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

                // 普通索引
                entity.HasIndex(m => m.SenderId);
                entity.HasIndex(m => m.ReceiverId);
                entity.HasIndex(m => m.ProductId);

                // Message -> User (Sender) (NoAction)
                entity.HasOne(m => m.Sender)
                    .WithMany(u => u.SentMessages)
                    .HasForeignKey(m => m.SenderId)
                    .OnDelete(DeleteBehavior.NoAction);

                // Message -> User (Receiver) (NoAction)
                entity.HasOne(m => m.Receiver)
                    .WithMany(u => u.ReceivedMessages)
                    .HasForeignKey(m => m.ReceiverId)
                    .OnDelete(DeleteBehavior.NoAction);

                // Message -> Product (SetNull：删除商品时保留消息)
                entity.HasOne(m => m.Product)
                    .WithMany(p => p.Messages)
                    .HasForeignKey(m => m.ProductId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // ================================================================
            // Review 配置
            // ================================================================
            modelBuilder.Entity<Review>(entity =>
            {
                entity.Property(r => r.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

                // 普通索引
                entity.HasIndex(r => r.OrderId);
                entity.HasIndex(r => r.ReviewerId);
                entity.HasIndex(r => r.TargetUserId);

                // Review -> Order (Restrict)
                entity.HasOne(r => r.Order)
                    .WithMany(o => o.Reviews)
                    .HasForeignKey(r => r.OrderId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Review -> User (Reviewer) (NoAction)
                entity.HasOne(r => r.Reviewer)
                    .WithMany(u => u.GivenReviews)
                    .HasForeignKey(r => r.ReviewerId)
                    .OnDelete(DeleteBehavior.NoAction);

                // Review -> User (TargetUser) (NoAction)
                entity.HasOne(r => r.TargetUser)
                    .WithMany(u => u.ReceivedReviews)
                    .HasForeignKey(r => r.TargetUserId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            // ================================================================
            // Complaint 配置
            // ================================================================
            modelBuilder.Entity<Complaint>(entity =>
            {
                entity.Property(c => c.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

                // 普通索引
                entity.HasIndex(c => c.Status);
                entity.HasIndex(c => c.ComplainantId);
                entity.HasIndex(c => c.TargetUserId);

                // Complaint -> User (Complainant) (NoAction)
                entity.HasOne(c => c.Complainant)
                    .WithMany(u => u.ComplaintsMade)
                    .HasForeignKey(c => c.ComplainantId)
                    .OnDelete(DeleteBehavior.NoAction);

                // Complaint -> User (TargetUser) (NoAction)
                entity.HasOne(c => c.TargetUser)
                    .WithMany(u => u.ComplaintsReceived)
                    .HasForeignKey(c => c.TargetUserId)
                    .OnDelete(DeleteBehavior.NoAction);

                // Complaint -> Product (SetNull)
                entity.HasOne(c => c.Product)
                    .WithMany(p => p.Complaints)
                    .HasForeignKey(c => c.ProductId)
                    .OnDelete(DeleteBehavior.SetNull);

                // Complaint -> Order (SetNull)
                entity.HasOne(c => c.Order)
                    .WithMany(o => o.Complaints)
                    .HasForeignKey(c => c.OrderId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // ================================================================
            // AiAuditLog 配置
            // ================================================================
            modelBuilder.Entity<AiAuditLog>(entity =>
            {
                entity.Property(a => a.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

                // 普通索引
                entity.HasIndex(a => a.AuditType);
                entity.HasIndex(a => a.RiskLevel);
                entity.HasIndex(a => a.UserId);

                // AiAuditLog -> User (Restrict)
                entity.HasOne(a => a.User)
                    .WithMany(u => u.AiAuditLogs)
                    .HasForeignKey(a => a.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                // AiAuditLog -> Product (SetNull)
                entity.HasOne(a => a.Product)
                    .WithMany(p => p.AiAuditLogs)
                    .HasForeignKey(a => a.ProductId)
                    .OnDelete(DeleteBehavior.SetNull);
            });
        }
    }
}
