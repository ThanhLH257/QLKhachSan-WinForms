using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace QLKhachSan.DAL.Models;

public partial class QlksContext : DbContext
{
    public QlksContext()
    {
    }

    public QlksContext(DbContextOptions<QlksContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Chucvu> Chucvus { get; set; }

    public virtual DbSet<Dichvu> Dichvus { get; set; }

    public virtual DbSet<Hoadon> Hoadons { get; set; }

    public virtual DbSet<Khachhang> Khachhangs { get; set; }

    public virtual DbSet<Loaiphong> Loaiphongs { get; set; }

    public virtual DbSet<Nhanvien> Nhanviens { get; set; }

    public virtual DbSet<Phieuthue> Phieuthues { get; set; }

    public virtual DbSet<Phong> Phongs { get; set; }

    public virtual DbSet<SudungDichvu> SudungDichvus { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=LAPTOP-UC4DN94D\\SQLEXPRESS;Database=QLKS;Integrated Security=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Chucvu>(entity =>
        {
            entity.HasKey(e => e.MaChucVu).HasName("PK__CHUCVU__D46395339B7B12E3");

            entity.ToTable("CHUCVU");

            entity.Property(e => e.MaChucVu)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.TenChucVu).HasMaxLength(50);
        });

        modelBuilder.Entity<Dichvu>(entity =>
        {
            entity.HasKey(e => e.MaDv).HasName("PK__DICHVU__2725865722331CC0");

            entity.ToTable("DICHVU");

            entity.Property(e => e.MaDv)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MaDV");
            entity.Property(e => e.DonGia).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.DonViThucHien).HasMaxLength(100);
            entity.Property(e => e.DonViTinh).HasMaxLength(20);
            entity.Property(e => e.TenDv)
                .HasMaxLength(100)
                .HasColumnName("TenDV");
        });

        modelBuilder.Entity<Hoadon>(entity =>
        {
            entity.HasKey(e => e.MaHoaDon).HasName("PK__HOADON__835ED13BE77BA8A1");

            entity.ToTable("HOADON");

            entity.HasIndex(e => e.MaPhieuThue, "UQ__HOADON__08322817C22C876D").IsUnique();

            entity.Property(e => e.GiamGia)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 0)");
            entity.Property(e => e.MaNvlapHd)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MaNVLapHD");
            entity.Property(e => e.NgayLapHd)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("NgayLapHD");
            entity.Property(e => e.PhuongThucThanhToan).HasMaxLength(50);
            entity.Property(e => e.TongThanhToan).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.TongTienDichVu).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.TongTienPhong).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(50)
                .HasDefaultValue("Đã thanh toán");

            entity.HasOne(d => d.MaNvlapHdNavigation).WithMany(p => p.Hoadons)
                .HasForeignKey(d => d.MaNvlapHd)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__HOADON__MaNVLapH__60A75C0F");

            entity.HasOne(d => d.MaPhieuThueNavigation).WithOne(p => p.Hoadon)
                .HasForeignKey<Hoadon>(d => d.MaPhieuThue)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__HOADON__MaPhieuT__5FB337D6");
        });

        modelBuilder.Entity<Khachhang>(entity =>
        {
            entity.HasKey(e => e.MaKh).HasName("PK__KHACHHAN__2725CF1E447A5E52");

            entity.ToTable("KHACHHANG");

            entity.HasIndex(e => e.Sdt, "UQ__KHACHHAN__CA1930A5FF6F629C").IsUnique();

            entity.HasIndex(e => e.Cmnd, "UQ__KHACHHAN__F67C8D0B67B29EDD").IsUnique();

            entity.Property(e => e.MaKh)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MaKH");
            entity.Property(e => e.Cmnd)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("CMND");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.GioiTinh).HasMaxLength(3);
            entity.Property(e => e.HoTen).HasMaxLength(100);
            entity.Property(e => e.Sdt)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("SDT");
        });

        modelBuilder.Entity<Loaiphong>(entity =>
        {
            entity.HasKey(e => e.MaLoaiPhong).HasName("PK__LOAIPHON__230212172413D7BC");

            entity.ToTable("LOAIPHONG");

            entity.Property(e => e.MaLoaiPhong)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.DonGia).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.TenLoaiPhong).HasMaxLength(100);
        });

        modelBuilder.Entity<Nhanvien>(entity =>
        {
            entity.HasKey(e => e.MaNv).HasName("PK__NHANVIEN__2725D70A4179ABBE");

            entity.ToTable("NHANVIEN");

            entity.HasIndex(e => e.Email, "UQ__NHANVIEN__A9D10534A31EDE83").IsUnique();

            entity.HasIndex(e => e.Sdt, "UQ__NHANVIEN__CA1930A59F8A7C95").IsUnique();

            entity.HasIndex(e => e.Cmnd, "UQ__NHANVIEN__F67C8D0B36E21CB2").IsUnique();

            entity.Property(e => e.MaNv)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MaNV");
            entity.Property(e => e.Cmnd)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("CMND");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.HoTen).HasMaxLength(100);
            entity.Property(e => e.MaChucVu)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.MatKhau)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Sdt)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("SDT");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(50)
                .HasDefaultValue("Đang làm việc");

            entity.HasOne(d => d.MaChucVuNavigation).WithMany(p => p.Nhanviens)
                .HasForeignKey(d => d.MaChucVu)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__NHANVIEN__MaChuc__47DBAE45");
        });

        modelBuilder.Entity<Phieuthue>(entity =>
        {
            entity.HasKey(e => e.MaPhieuThue).HasName("PK__PHIEUTHU__083228164B48F006");

            entity.ToTable("PHIEUTHUE");

            entity.Property(e => e.MaKh)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MaKH");
            entity.Property(e => e.MaNvlapPhieu)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MaNVLapPhieu");
            entity.Property(e => e.MaPhong)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.NgayCheckIn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NgayCheckOutThucTe)
                .HasColumnType("datetime")
                .HasColumnName("NgayCheckOut_ThucTe");
            entity.Property(e => e.TrangThaiPhieu)
                .HasMaxLength(50)
                .HasDefaultValue("Đã check-in");

            entity.HasOne(d => d.MaKhNavigation).WithMany(p => p.Phieuthues)
                .HasForeignKey(d => d.MaKh)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PHIEUTHUE__MaKH__5165187F");

            entity.HasOne(d => d.MaNvlapPhieuNavigation).WithMany(p => p.Phieuthues)
                .HasForeignKey(d => d.MaNvlapPhieu)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PHIEUTHUE__MaNVL__534D60F1");

            entity.HasOne(d => d.MaPhongNavigation).WithMany(p => p.Phieuthues)
                .HasForeignKey(d => d.MaPhong)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PHIEUTHUE__MaPho__52593CB8");
        });

        modelBuilder.Entity<Phong>(entity =>
        {
            entity.HasKey(e => e.MaPhong).HasName("PK__PHONG__20BD5E5B8063A937");

            entity.ToTable("PHONG");

            entity.Property(e => e.MaPhong)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.MaLoaiPhong)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.TenPhong).HasMaxLength(50);
            entity.Property(e => e.TrangThai)
                .HasMaxLength(50)
                .HasDefaultValue("Trống");

            entity.HasOne(d => d.MaLoaiPhongNavigation).WithMany(p => p.Phongs)
                .HasForeignKey(d => d.MaLoaiPhong)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PHONG__MaLoaiPho__4BAC3F29");
        });

        modelBuilder.Entity<SudungDichvu>(entity =>
        {
            entity.HasKey(e => e.MaCtdv).HasName("PK__SUDUNG_D__1E4E40E63031D64E");

            entity.ToTable("SUDUNG_DICHVU");

            entity.Property(e => e.MaCtdv).HasColumnName("MaCTDV");
            entity.Property(e => e.MaDv)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MaDV");
            entity.Property(e => e.NgaySuDung)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ThanhTien).HasColumnType("decimal(18, 0)");

            entity.HasOne(d => d.MaDvNavigation).WithMany(p => p.SudungDichvus)
                .HasForeignKey(d => d.MaDv)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SUDUNG_DIC__MaDV__59063A47");

            entity.HasOne(d => d.MaPhieuThueNavigation).WithMany(p => p.SudungDichvus)
                .HasForeignKey(d => d.MaPhieuThue)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SUDUNG_DI__MaPhi__5812160E");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
