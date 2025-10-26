using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using QLKhachSan.DAL.Models; // Đảm bảo using đúng namespace Models

namespace QLKhachSan.DAL
{
    /*
     * Lớp này chỉ được dùng bởi các công cụ EF Core (như khi chạy Scaffold-DbContext).
     * Nó cung cấp một cách để tạo DbContext tại thời điểm thiết kế,
     * sử dụng một chuỗi kết nối được hard-code (chỉ dùng cho design-time).
     */
    public class QlksContextFactory : IDesignTimeDbContextFactory<QlksContext>
    {
        public QlksContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<QlksContext>();

            // !!! Quan trọng: Cung cấp chuỗi kết nối trực tiếp ở đây !!!
            // Công cụ EF Core sẽ dùng chuỗi này khi chạy lệnh,
            // không liên quan đến appsettings.json khi ứng dụng chạy thực tế.
            optionsBuilder.UseSqlServer("Server=LAPTOP-UC4DN94D\\SQLEXPRESS;Database=QLKS;Integrated Security=True;TrustServerCertificate=True");
            // Nhớ thay đổi Server=... cho đúng máy của bạn

            return new QlksContext(optionsBuilder.Options);
        }
    }
}