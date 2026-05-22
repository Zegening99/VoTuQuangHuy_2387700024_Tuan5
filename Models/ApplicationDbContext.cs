using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Tuần_5_EntityFramework.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Book> Books { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình kiểu decimal
            modelBuilder.Entity<Book>()
                .Property(b => b.Price)
                .HasColumnType("decimal(18, 2)");

            modelBuilder.Entity<Book>()
                .Property(b => b.OriginalPrice)
                .HasColumnType("decimal(18, 2)");

            // Seed dữ liệu Chủ đề
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Cuộc sống" },
                new Category { CategoryId = 2, CategoryName = "Lập trình" },
                new Category { CategoryId = 3, CategoryName = "Sức khỏe" },
                new Category { CategoryId = 4, CategoryName = "Kinh doanh" },
                new Category { CategoryId = 5, CategoryName = "Văn học" }
            );

            // Seed dữ liệu Sách
            modelBuilder.Entity<Book>().HasData(
                new Book
                {
                    BookId = 1,
                    Title = "Cuộc Sống Đẹp Đẽ Đến Mức Khó Tin",
                    Author = "Nguyễn Nhật Ánh",
                    Price = 61600,
                    OriginalPrice = 89000,
                    Description = "Cuốn sách dạy bạn trân trọng những điều bình dị trong cuộc sống hằng ngày.",
                    Quantity = 50,
                    Genre = "Tâm lý - Kỹ năng sống",
                    DeliveryTime = "Giao hàng toàn quốc",
                    CategoryId = 1,
                    ImagePath = null
                },
                new Book
                {
                    BookId = 2,
                    Title = "Lập Trình C# Cơ Bản",
                    Author = "Nguyễn Văn A",
                    Price = 120000,
                    OriginalPrice = 150000,
                    Description = "Giáo trình lập trình C# từ căn bản đến nâng cao.",
                    Quantity = 30,
                    Genre = "Công nghệ thông tin",
                    DeliveryTime = "Giao hàng toàn quốc",
                    CategoryId = 2,
                    ImagePath = null
                },
                new Book
                {
                    BookId = 3,
                    Title = "Sức Khỏe Vàng",
                    Author = "Trần Thị B",
                    Price = 85000,
                    OriginalPrice = 110000,
                    Description = "Bí quyết duy trì sức khỏe tốt trong cuộc sống hiện đại.",
                    Quantity = 40,
                    Genre = "Sức khỏe - Y học",
                    DeliveryTime = "Giao hàng toàn quốc",
                    CategoryId = 3,
                    ImagePath = null
                }
            );
        }
    }

    public class ApplicationDbContextFactory
        : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\MSSQLLocalDB;Database=BookStoreDb;" +
                "Trusted_Connection=True;TrustServerCertificate=True");
            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
}