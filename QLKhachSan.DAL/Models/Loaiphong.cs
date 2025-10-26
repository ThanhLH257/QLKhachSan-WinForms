using System;
using System.Collections.Generic;

namespace QLKhachSan.DAL.Models;

public partial class Loaiphong
{
    public string MaLoaiPhong { get; set; } = null!;

    public string TenLoaiPhong { get; set; } = null!;

    public decimal DonGia { get; set; }

    public virtual ICollection<Phong> Phongs { get; set; } = new List<Phong>();
}
