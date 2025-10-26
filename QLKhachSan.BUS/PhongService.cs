using Microsoft.EntityFrameworkCore; // Cần dùng cho .Include()
using QLKhachSan.DAL.Models; // Gọi DAL để dùng QlksContext và các Models
using System.Collections.Generic;
using System.Linq;

namespace QLKhachSan.BUS
{
    // Đây là class xử lý logic cho "Phòng"
    public class PhongService
    {
        // =========================================================================
        //  NGUYÊN TẮC:
        //  Mỗi lần cần làm việc với CSDL, hãy tạo một context mới bằng "using".
        //  Điều này đảm bảo kết nối được đóng/mở đúng cách và an toàn.
        // =========================================================================

        /// <summary>
        /// Hàm này lấy TẤT CẢ phòng (kèm theo thông tin Loại phòng)
        /// (Dùng để nạp vào DataGridView)
        /// </summary>
        public List<Phong> GetTatCaPhong()
        {
            using (var context = new QlksContext())
            {
                // .Include(p => p.MaLoaiPhongNavigation)
                //      là lệnh JOIN với bảng LoaiPhong.
                //      (EF Core tự tạo tên "MaLoaiPhongNavigation" để liên kết)
                return context.Phongs
                              .Include(p => p.MaLoaiPhongNavigation)
                              .ToList();
            }
        }

        /// <summary>
        /// Hàm này chỉ lấy TẤT CẢ loại phòng
        /// (Dùng để nạp vào ComboBox "Loại phòng")
        /// </summary>
        public List<Loaiphong> GetTatCaLoaiPhong()
        {
            using (var context = new QlksContext())
            {
                return context.Loaiphongs.ToList();
            }
        }

        /// <summary>
        /// Hàm Thêm, Sửa, Xóa (Dùng cho các nút bấm)
        /// </summary>
        public void ThemPhong(Phong phong)
        {
            using (var context = new QlksContext())
            {
                context.Phongs.Add(phong);
                context.SaveChanges(); // Lưu thay đổi xuống CSDL
            }
        }

        public void SuaPhong(Phong phong)
        {
            using (var context = new QlksContext())
            {
                context.Phongs.Update(phong);
                context.SaveChanges();
            }
        }

        public void XoaPhong(string maPhong)
        {
            using (var context = new QlksContext())
            {
                // Tìm phòng cần xóa
                var phong = context.Phongs.Find(maPhong);
                if (phong != null)
                {
                    context.Phongs.Remove(phong);
                    context.SaveChanges();
                }
            }
        }
        // Thêm hàm này vào PhongService.cs
        public Phong? GetPhongById(string maPhong)
        {
            using (var context = new QlksContext())
            {
                // Include cả Loại phòng để có thể lấy Tên loại phòng nếu cần
                return context.Phongs
                              .Include(p => p.MaLoaiPhongNavigation)
                              .FirstOrDefault(p => p.MaPhong == maPhong);
            }
        }
    }
}