using QLKhachSan.DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace QLKhachSan.BUS
{
    public class LoaiPhongService
    {
        public List<Loaiphong> GetTatCaLoaiPhong()
        {
            using (var context = new QlksContext())
            {
                return context.Loaiphongs.ToList();
            }
        }
    }
}