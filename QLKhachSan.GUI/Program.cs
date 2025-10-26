using QLKhachSan.DAL.Models;
using System.Windows.Forms;

namespace QLKhachSan.GUI
{
    internal static class Program
    {
        // Biến toàn cục để giữ thông tin nhân viên đăng nhập
        public static Nhanvien? NhanVienHienTai = null;

        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Vòng lặp xử lý đăng nhập / đăng xuất
            while (true)
            {
                // 1. Mở form Đăng nhập
                frmDangNhap fLogin = new frmDangNhap();
                Application.Run(fLogin);

                // 2. Nếu đăng nhập thành công (fLogin đã gán NhanVienHienTai)
                if (NhanVienHienTai != null)
                {
                    // 3. Mở form Chính
                    frmMain fMain = new frmMain();
                    Application.Run(fMain);

                    // 4. Nếu fMain đóng (tức là đăng xuất), 
                    // NhanVienHienTai sẽ bị set về null và vòng lặp bắt đầu lại
                    if (NhanVienHienTai == null)
                    {
                        continue; // Quay lại vòng lặp để hiện frmDangNhap
                    }
                    else
                    {
                        // Nếu fMain đóng mà không phải do đăng xuất (ví dụ, nhấn X)
                        break; // Thoát ứng dụng
                    }
                }
                else
                {
                    // Nếu fLogin đóng mà không đăng nhập thành công (nhấn Thoát)
                    break; // Thoát ứng dụng
                }
            }
        }
    }
}