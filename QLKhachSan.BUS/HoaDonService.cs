using Microsoft.EntityFrameworkCore; // Phải thêm cái này
using QLKhachSan.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace QLKhachSan.BUS
{
    public class HoaDonService
    {
        // =================================================================
        // == HÀM BỔ SUNG (CHO TAB HÓA ĐƠN) ==
        // =================================================================
        /// <summary>
        /// Lấy thông tin chi tiết tiền phòng dựa trên Mã Phiếu Thuê
        /// </summary>
        public object GetChiTietTienPhong(int maPhieuThue)
        {
            using (var context = new QlksContext())
            {
                var phieuThue = context.Phieuthues
                                    .Include(p => p.MaPhongNavigation) // Join sang bảng Phòng
                                    .ThenInclude(ph => ph.MaLoaiPhongNavigation) // Join tiếp sang Loại Phòng
                                    .FirstOrDefault(p => p.MaPhieuThue == maPhieuThue);

                if (phieuThue == null)
                    throw new Exception("Không tìm thấy phiếu thuê.");

                var tenPhong = phieuThue.MaPhongNavigation.TenPhong;
                var donGia = phieuThue.MaPhongNavigation.MaLoaiPhongNavigation.DonGia;
                var soNgay = phieuThue.SoNgayThue;
                var thanhTien = donGia * soNgay;

                // Trả về một object (kiểu vô danh) khớp với DataGridView
                return new
                {
                    TenMuc = $"Tiền phòng ({tenPhong})",
                    DonGia = donGia,
                    SoLuong = soNgay,
                    ThanhTien = thanhTien
                };
            }
        }

        // =================================================================
        // == HÀM BỔ SUNG (CHO TAB HÓA ĐƠN) ==
        // =================================================================
        /// <summary>
        /// Lấy danh sách chi tiết dịch vụ đã sử dụng của 1 phiếu thuê
        /// </summary>
        public List<SudungDichvu> GetChiTietDichVu(int maPhieuThue)
        {
            using (var context = new QlksContext())
            {
                return context.SudungDichvus
                              .Include(sdv => sdv.MaDvNavigation) // Join sang bảng Dịch Vụ
                              .Where(sdv => sdv.MaPhieuThue == maPhieuThue)
                              .ToList();
            }
        }


        /// <summary>
        /// Hàm này xử lý nghiệp vụ Lập Hóa Đơn (Check-out)
        /// </summary>
        public void LapHoaDon(Hoadon hd)
        {
            using (var context = new QlksContext())
            {
                // 1. Thêm hóa đơn
                context.Hoadons.Add(hd);

                // 2. Cập nhật phiếu thuê thành "Đã check-out"
                var phieuThue = context.Phieuthues.Find(hd.MaPhieuThue);
                if (phieuThue != null)
                {
                    phieuThue.TrangThaiPhieu = "Đã check-out";
                    phieuThue.NgayCheckOutThucTe = System.DateTime.Now; // Đã sửa tên
                    context.Phieuthues.Update(phieuThue);

                    // 3. Cập nhật phòng về "Trống"
                    var phong = context.Phongs.Find(phieuThue.MaPhong);
                    if (phong != null)
                    {
                        phong.TrangThai = "Trống"; // Hoặc "Đang dọn" tùy nghiệp vụ
                        context.Phongs.Update(phong);
                    }
                }

                // 4. Lưu tất cả thay đổi
                context.SaveChanges();
            }
        }
        /// <summary>
        /// Lấy thông tin hóa đơn dựa vào Mã Phiếu Thuê
        /// </summary>
        public Hoadon? GetHoaDonByPhieuThue(int maPhieuThue)
        {
            using (var context = new QlksContext())
            {
                return context.Hoadons.FirstOrDefault(hd => hd.MaPhieuThue == maPhieuThue);
            }
        }
    }
}