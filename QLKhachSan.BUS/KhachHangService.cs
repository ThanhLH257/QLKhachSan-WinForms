using QLKhachSan.DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace QLKhachSan.BUS
{
    public class KhachHangService
    {
        public List<Khachhang> GetTatCaKhachHang()
        {
            using (var context = new QlksContext())
            {
                return context.Khachhangs.ToList();
            }
        }

        public void ThemKhachHang(Khachhang kh)
        {
            using (var context = new QlksContext())
            {
                context.Khachhangs.Add(kh);
                context.SaveChanges();
            }
        }

        public void SuaKhachHang(Khachhang kh)
        {
            using (var context = new QlksContext())
            {
                context.Khachhangs.Update(kh);
                context.SaveChanges();
            }
        }

        public void XoaKhachHang(string maKH)
        {
            using (var context = new QlksContext())
            {
                var kh = context.Khachhangs.Find(maKH);
                if (kh != null)
                {
                    context.Khachhangs.Remove(kh);
                    context.SaveChanges();
                }
            }
        }
        /// <summary>
        /// Lấy khách hàng theo Mã KH
        /// </summary>
        public Khachhang? GetKhachHangById(string maKH)
        {
            using (var context = new QlksContext())
            {
                return context.Khachhangs.Find(maKH);
            }
        }
    }
}