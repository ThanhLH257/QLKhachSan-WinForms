using QLKhachSan.DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace QLKhachSan.BUS
{
    public class SuDungDichVuService
    {
        /// <summary>
        /// Hàm này xử lý nghiệp vụ Đặt dịch vụ
        /// </summary>
        public void ThemDichVuVaoPhieuThue(int maPhieuThue, string maDV, int soLuong)
        {
            using (var context = new QlksContext())
            {
                // 1. Lấy đơn giá của dịch vụ
                var dichVu = context.Dichvus.Find(maDV);
                if (dichVu == null) return; // Không tìm thấy dịch vụ

                decimal donGia = dichVu.DonGia;

                // 2. Tạo chi tiết sử dụng dịch vụ
                SudungDichvu suDungMoi = new SudungDichvu
                {
                    MaPhieuThue = maPhieuThue,
                    MaDv = maDV,
                    SoLuong = soLuong,
                    NgaySuDung = System.DateTime.Now,
                    ThanhTien = soLuong * donGia
                };
                context.SudungDichvus.Add(suDungMoi);

                // 3. Lưu thay đổi
                context.SaveChanges();
            }
        }
    }
}