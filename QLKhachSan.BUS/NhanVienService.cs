using QLKhachSan.DAL.Models;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore; // Cần cho .Include()

namespace QLKhachSan.BUS
{
    public class NhanVienService
    {
        public List<Nhanvien> GetTatCaNhanVien()
        {
            using (var context = new QlksContext())
            {
                // .Include("MaChucVuNavigation") là JOIN sang bảng ChucVu
                return context.Nhanviens
                              .Include(nv => nv.MaChucVuNavigation)
                              .ToList();
            }
        }

        // =================================================================
        // == HÀM BỔ SUNG (CHO frmQuanLy - Sửa Nhân Viên) ==
        // =================================================================
        /// <summary>
        /// Lấy thông tin chi tiết của một nhân viên theo Mã NV
        /// </summary>
        public Nhanvien GetNhanVien(string maNV)
        {
            using (var context = new QlksContext())
            {
                // Dùng FindAsync hoặc FirstOrDefaultAsync nếu muốn bất đồng bộ
                return context.Nhanviens.Find(maNV);
            }
        }

        public List<Chucvu> GetTatCaChucVu()
        {
            using (var context = new QlksContext())
            {
                return context.Chucvus.ToList();
            }
        }

        public void ThemNhanVien(Nhanvien nv)
        {
            using (var context = new QlksContext())
            {
                context.Nhanviens.Add(nv);
                context.SaveChanges();
            }
        }

        public void SuaNhanVien(Nhanvien nv)
        {
            using (var context = new QlksContext())
            {
                context.Nhanviens.Update(nv);
                context.SaveChanges();
            }
        }

        public void XoaNhanVien(string maNV)
        {
            using (var context = new QlksContext())
            {
                var nv = context.Nhanviens.Find(maNV);
                if (nv != null)
                {
                    context.Nhanviens.Remove(nv);
                    context.SaveChanges();
                }
                // Nếu không tìm thấy, có thể throw Exception hoặc return false tùy logic
            }
        }
    }
}