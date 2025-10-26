using System;
using System.Collections.Generic;

namespace QLKhachSan.DAL.Models;

public partial class Phong
{
    public string MaPhong { get; set; } = null!;

    public string TenPhong { get; set; } = null!;

    public string MaLoaiPhong { get; set; } = null!;

    public string TrangThai { get; set; } = null!;

    public virtual Loaiphong MaLoaiPhongNavigation { get; set; } = null!;

    public virtual ICollection<Phieuthue> Phieuthues { get; set; } = new List<Phieuthue>();
}
