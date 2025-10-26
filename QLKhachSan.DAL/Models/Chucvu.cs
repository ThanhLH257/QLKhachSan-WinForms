using System;
using System.Collections.Generic;

namespace QLKhachSan.DAL.Models;

public partial class Chucvu
{
    public string MaChucVu { get; set; } = null!;

    public string TenChucVu { get; set; } = null!;

    public virtual ICollection<Nhanvien> Nhanviens { get; set; } = new List<Nhanvien>();
}
