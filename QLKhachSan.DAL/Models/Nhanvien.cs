using System;
using System.Collections.Generic;

namespace QLKhachSan.DAL.Models;

public partial class Nhanvien
{
    public string MaNv { get; set; } = null!;

    public string HoTen { get; set; } = null!;

    public string MaChucVu { get; set; } = null!;

    public string? Cmnd { get; set; }

    public string? Sdt { get; set; }

    public string? Email { get; set; }

    public string MatKhau { get; set; } = null!;

    public string? TrangThai { get; set; }

    public virtual ICollection<Hoadon> Hoadons { get; set; } = new List<Hoadon>();

    public virtual Chucvu MaChucVuNavigation { get; set; } = null!;

    public virtual ICollection<Phieuthue> Phieuthues { get; set; } = new List<Phieuthue>();
}
