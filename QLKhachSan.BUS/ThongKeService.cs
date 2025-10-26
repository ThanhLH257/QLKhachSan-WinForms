using QLKhachSan.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace QLKhachSan.BUS
{
    public class ThongKeService
    {
        /// <summary>
        /// Hàm lấy danh sách hóa đơn theo ngày
        /// </summary>
        public List<Hoadon> ThongKeDoanhThu(DateTime tuNgay, DateTime denNgay)
        {
            using (var context = new QlksContext())
            {
                return context.Hoadons
                    .Where(hd => hd.NgayLapHd >= tuNgay && hd.NgayLapHd <= denNgay)
                    .ToList();
            }
        }
    }
}