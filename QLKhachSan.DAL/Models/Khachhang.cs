using System;
using System.Collections.Generic;

namespace QLKhachSan.DAL.Models;

public partial class Khachhang
{
    public string MaKh { get; set; } = null!;

    public string HoTen { get; set; } = null!;

    public string Cmnd { get; set; } = null!;

    public string? Sdt { get; set; }

    public string? GioiTinh { get; set; }

    public int? NamSinh { get; set; }

    public string? Email { get; set; }

    public virtual ICollection<Phieuthue> Phieuthues { get; set; } = new List<Phieuthue>();
}
