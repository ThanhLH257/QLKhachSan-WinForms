using System;
using System.Collections.Generic;

namespace QLKhachSan.DAL.Models;

public partial class Hoadon
{
    public int MaHoaDon { get; set; }

    public int MaPhieuThue { get; set; }

    public string MaNvlapHd { get; set; } = null!;

    public DateTime NgayLapHd { get; set; }

    public decimal TongTienPhong { get; set; }

    public decimal TongTienDichVu { get; set; }

    public decimal? GiamGia { get; set; }

    public decimal TongThanhToan { get; set; }

    public string? PhuongThucThanhToan { get; set; }

    public string? TrangThai { get; set; }

    public virtual Nhanvien MaNvlapHdNavigation { get; set; } = null!;

    public virtual Phieuthue MaPhieuThueNavigation { get; set; } = null!;
}
