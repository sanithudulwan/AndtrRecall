using Medical_Device_Safety_Recall.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Medical_Device_Safety_Recall.Data
{
    // The database context. Each DbSet becomes a table in SQL Server.
    // It inherits IdentityDbContext so the Identity tables (users, roles) are created too.
    public class AppDBContext : IdentityDbContext<ApplicationUser>
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {
        }

        public DbSet<Notice> Notices { get; set; }
        public DbSet<RiskReview> Reviews { get; set; }
        public DbSet<ReviewNotice> ReviewNotices { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<SharedFinding> SharedFindings { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);   // keep the Identity table settings

            // SQL Server does not allow two "cascade delete" paths to the same table,
            // so these links use Restrict (you cannot delete a user or notice that is still used).
            builder.Entity<RiskReview>().HasOne(r => r.Employee).WithMany()
                .HasForeignKey(r => r.EmployeeId).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Comment>().HasOne(c => c.Author).WithMany()
                .HasForeignKey(c => c.AuthorId).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<SharedFinding>().HasOne(s => s.Customer).WithMany()
                .HasForeignKey(s => s.CustomerId).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ReviewNotice>().HasOne(i => i.Notice).WithMany()
                .HasForeignKey(i => i.NoticeId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
