using System;
using System.Collections.Generic;

namespace QLKhachSan.DAL.Models;

public partial class Phieuthue
{
    public int MaPhieuThue { get; set; }

    public string MaKh { get; set; } = null!;

    public string MaPhong { get; set; } = null!;

    public string MaNvlapPhieu { get; set; } = null!;

    public DateTime NgayCheckIn { get; set; }

    public int SoNgayThue { get; set; }

    public DateTime? NgayCheckOutThucTe { get; set; }

    public string TrangThaiPhieu { get; set; } = null!;

    public virtual Hoadon? Hoadon { get; set; }

    public virtual Khachhang MaKhNavigation { get; set; } = null!;

    public virtual Nhanvien MaNvlapPhieuNavigation { get; set; } = null!;

    public virtual Phong MaPhongNavigation { get; set; } = null!;

    public virtual ICollection<SudungDichvu> SudungDichvus { get; set; } = new List<SudungDichvu>();
}
