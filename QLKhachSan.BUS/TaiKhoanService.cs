using QLKhachSan.DAL.Models;
using System.Linq;

namespace QLKhachSan.BUS
{
    public class TaiKhoanService
    {
        /// <summary>
        /// Hàm kiểm tra đăng nhập
        /// </summary>
        /// <param name="sdtOrEmail">Người dùng nhập SĐT hoặc Email</param>
        /// <param name="matKhau">Mật khẩu</param>
        /// <returns>Trả về NhanVien nếu đăng nhập thành công, ngược lại trả về null</returns>
        public Nhanvien KiemTraDangNhap(string sdtOrEmail, string matKhau)
        {
            using (var context = new QlksContext())
            {
                // Tìm tài khoản theo SĐT hoặc Email
                var taiKhoan = context.Nhanviens
                    .FirstOrDefault(nv => (nv.Sdt == sdtOrEmail || nv.Email == sdtOrEmail));

                // Nếu tìm thấy tài khoản
                if (taiKhoan != null)
                {
                    // Kiểm tra xem mật khẩu có khớp không
                    // LƯU Ý: Trong dự án thật, bạn phải mã hóa mật khẩu
                    if (taiKhoan.MatKhau == matKhau)
                    {
                        return taiKhoan; // Đăng nhập thành công
                    }
                }

                return null; // Đăng nhập thất bại
            }
        }
    }
}