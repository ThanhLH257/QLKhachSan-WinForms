using Microsoft.EntityFrameworkCore; // Phải thêm cái này
using QLKhachSan.DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace QLKhachSan.BUS
{
    public class PhieuThueService
    {
        /// <summary>
        /// Hàm này xử lý nghiệp vụ Đặt phòng / Check-in
        /// </summary>
        public void DatPhong(string maKH, string maPhong, string maNV, int soNgayThue)
        {
            using (var context = new QlksContext())
            {
                // 1. Tạo phiếu thuê mới
                Phieuthue phieuThueMoi = new Phieuthue
                {
                    MaKh = maKH,
                    MaPhong = maPhong,
                    MaNvlapPhieu = maNV,
                    NgayCheckIn = System.DateTime.Now,
                    SoNgayThue = soNgayThue,
                    TrangThaiPhieu = "Đã check-in"
                };
                context.Phieuthues.Add(phieuThueMoi);

                // 2. Cập nhật trạng thái phòng thành "Đang ở"
                var phong = context.Phongs.Find(maPhong);
                if (phong != null)
                {
                    phong.TrangThai = "Đang ở";
                    context.Phongs.Update(phong);
                }

                // 3. Lưu tất cả thay đổi
                context.SaveChanges();
            }
        }

        // =================================================================
        // == HÀM BỔ SUNG (CHO TAB ĐẶT DỊCH VỤ) ==
        // =================================================================
        /// <summary>
        /// Lấy danh sách các phiếu thuê đang ở (chưa check-out)
        /// </summary>
        public List<Phieuthue> GetPhieuThueDangO()
        {
            using (var context = new QlksContext())
            {
                return context.Phieuthues
                              .Include(p => p.MaKhNavigation) // Join sang bảng Khách hàng
                              .Where(p => p.TrangThaiPhieu == "Đã check-in")
                              .ToList();
            }
        }

        // =================================================================
        // == HÀM BỔ SUNG (CHO TAB HÓA ĐƠN) ==
        // =================================================================
        /// <summary>
        /// Lấy danh sách phiếu thuê theo trạng thái (Đã check-in / Đã check-out)
        /// </summary>
        public List<Phieuthue> GetPhieuThueTheoTrangThai(string trangThai)
        {
            using (var context = new QlksContext())
            {
                return context.Phieuthues
                              .Include(p => p.MaKhNavigation) // Join sang bảng Khách hàng
                              .Where(p => p.TrangThaiPhieu == trangThai)
                              .ToList();
            }
        }
        /// <summary>
        /// Lấy thông tin chi tiết 1 phiếu thuê theo Mã Phiếu Thuê
        /// </summary>
        public Phieuthue? GetPhieuThueById(int maPhieuThue)
        {
            using (var context = new QlksContext())
            {
                // Include các bảng liên quan cần thiết cho hóa đơn
                return context.Phieuthues
                              .Include(p => p.MaKhNavigation) // Khách hàng
                              .Include(p => p.MaPhongNavigation) // Phòng
                                  .ThenInclude(ph => ph.MaLoaiPhongNavigation) // Loại phòng
                              .FirstOrDefault(p => p.MaPhieuThue == maPhieuThue);
            }
        }
    }
}