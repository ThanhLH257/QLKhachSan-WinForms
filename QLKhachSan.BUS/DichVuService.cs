using QLKhachSan.DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace QLKhachSan.BUS
{
    public class DichVuService
    {
        public List<Dichvu> GetTatCaDichVu()
        {
            using (var context = new QlksContext())
            {
                return context.Dichvus.ToList();
            }
        }

        public void ThemDichVu(Dichvu dv)
        {
            using (var context = new QlksContext())
            {
                context.Dichvus.Add(dv);
                context.SaveChanges();
            }
        }

        public void SuaDichVu(Dichvu dv)
        {
            using (var context = new QlksContext())
            {
                context.Dichvus.Update(dv);
                context.SaveChanges();
            }
        }

        public void XoaDichVu(string maDV)
        {
            using (var context = new QlksContext())
            {
                var dv = context.Dichvus.Find(maDV);
                if (dv != null)
                {
                    context.Dichvus.Remove(dv);
                    context.SaveChanges();
                }
            }
        }
    }
}