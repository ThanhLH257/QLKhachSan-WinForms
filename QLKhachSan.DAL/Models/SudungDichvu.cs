using System;
using System.Collections.Generic;

namespace QLKhachSan.DAL.Models;

public partial class SudungDichvu
{
    public int MaCtdv { get; set; }

    public int MaPhieuThue { get; set; }

    public string MaDv { get; set; } = null!;

    public DateTime? NgaySuDung { get; set; }

    public int SoLuong { get; set; }

    public decimal ThanhTien { get; set; }

    public virtual Dichvu MaDvNavigation { get; set; } = null!;

    public virtual Phieuthue MaPhieuThueNavigation { get; set; } = null!;
}
