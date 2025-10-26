using System;
using System.Collections.Generic;

namespace QLKhachSan.DAL.Models;

public partial class Dichvu
{
    public string MaDv { get; set; } = null!;

    public string TenDv { get; set; } = null!;

    public string? DonViThucHien { get; set; }

    public decimal DonGia { get; set; }

    public string? DonViTinh { get; set; }

    public virtual ICollection<SudungDichvu> SudungDichvus { get; set; } = new List<SudungDichvu>();
}
