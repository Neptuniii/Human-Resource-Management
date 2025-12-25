using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace QlyNhanSu.Models;

public partial class QlyNhanSuContext : DbContext
{
    public QlyNhanSuContext()
    {
    }

    public QlyNhanSuContext(DbContextOptions<QlyNhanSuContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AnhMatMau> AnhMatMaus { get; set; }

    public virtual DbSet<BaoHiem> BaoHiems { get; set; }

    public virtual DbSet<CapPhatTaiSan> CapPhatTaiSans { get; set; }

    public virtual DbSet<ChamCong> ChamCongs { get; set; }

    public virtual DbSet<ChucVu> ChucVus { get; set; }

    public virtual DbSet<Don> Dons { get; set; }

    public virtual DbSet<HopDong> HopDongs { get; set; }

    public virtual DbSet<LoaiDon> LoaiDons { get; set; }

    public virtual DbSet<Luong> Luongs { get; set; }

    public virtual DbSet<NghiPhep> NghiPheps { get; set; }

    public virtual DbSet<NghiThaiSan> NghiThaiSans { get; set; }

    public virtual DbSet<NhanVien> NhanViens { get; set; }

    public virtual DbSet<PhongBan> PhongBans { get; set; }

    public virtual DbSet<TaiKhoan> TaiKhoans { get; set; }

    public virtual DbSet<TaiSan> TaiSans { get; set; }

    public virtual DbSet<ThuongPhat> ThuongPhats { get; set; }

    public virtual DbSet<UngLuong> UngLuongs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=DefaultConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AnhMatMau>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__AnhMatMa__3214EC07593DA7E6");

            entity.ToTable("AnhMatMau");

            entity.Property(e => e.IdNv).HasColumnName("IdNV");
            entity.Property(e => e.Path).HasMaxLength(500);

            entity.HasOne(d => d.IdNvNavigation).WithMany(p => p.AnhMatMaus)
                .HasForeignKey(d => d.IdNv)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__AnhMatMau__IdNV__02FC7413");
        });

        modelBuilder.Entity<BaoHiem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__BaoHiem__3214EC07D39BEE82");

            entity.ToTable("BaoHiem");

            entity.Property(e => e.IdNv).HasColumnName("IdNV");
            entity.Property(e => e.NgayKtbhxh).HasColumnName("NgayKTBHXH");
            entity.Property(e => e.NgayKtbhyt).HasColumnName("NgayKTBHYT");
            entity.Property(e => e.NgayTgbhxh).HasColumnName("NgayTGBHXH");
            entity.Property(e => e.NgayTgbhyt).HasColumnName("NgayTGBHYT");
            entity.Property(e => e.NoiCapBhyt)
                .HasMaxLength(255)
                .HasColumnName("NoiCapBHYT");
            entity.Property(e => e.SoBhxh).HasColumnName("SoBHXH");
            entity.Property(e => e.SoBhyt).HasColumnName("SoBHYT");

            entity.HasOne(d => d.IdNvNavigation).WithMany(p => p.BaoHiems)
                .HasForeignKey(d => d.IdNv)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BaoHiem_NhanVien");
        });

        modelBuilder.Entity<CapPhatTaiSan>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__CapPhatT__3214EC077F0AD540");

            entity.ToTable("CapPhatTaiSan");

            entity.Property(e => e.LyDoCapPhat).HasMaxLength(255);
            entity.Property(e => e.LyDoThuHoi).HasMaxLength(255);
            entity.Property(e => e.MaNv).HasColumnName("MaNV");
            entity.Property(e => e.MaTs).HasColumnName("MaTS");
            entity.Property(e => e.TrangThai).HasMaxLength(50);

            entity.HasOne(d => d.MaNvNavigation).WithMany(p => p.CapPhatTaiSans)
                .HasForeignKey(d => d.MaNv)
                .HasConstraintName("FK__CapPhatTai__MaNV__59FA5E80");

            entity.HasOne(d => d.MaTsNavigation).WithMany(p => p.CapPhatTaiSans)
                .HasForeignKey(d => d.MaTs)
                .HasConstraintName("FK__CapPhatTai__MaTS__5AEE82B9");
        });

        modelBuilder.Entity<ChamCong>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ChamCong__3214EC0730C7024B");

            entity.ToTable("ChamCong");

            entity.Property(e => e.MaNv).HasColumnName("MaNV");

            entity.HasOne(d => d.MaNvNavigation).WithMany(p => p.ChamCongs)
                .HasForeignKey(d => d.MaNv)
                .HasConstraintName("FK__ChamCong__MaNV__5441852A");
        });

        modelBuilder.Entity<ChucVu>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ChucVu__3214EC07762D652E");

            entity.ToTable("ChucVu");

            entity.Property(e => e.MaCv)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasComputedColumnSql("('CV'+right('00'+CONVERT([varchar](10),[Id]),(2)))", true)
                .HasColumnName("MaCV");
            entity.Property(e => e.TenCv)
                .HasMaxLength(100)
                .HasColumnName("TenCV");
        });

        modelBuilder.Entity<Don>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Don__3214EC074A51F197");

            entity.ToTable("Don");

            entity.Property(e => e.LyDo).HasMaxLength(200);
            entity.Property(e => e.MaDon)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasComputedColumnSql("('D'+right('0000'+CONVERT([varchar](10),[Id]),(4)))", true);
            entity.Property(e => e.MaNv).HasColumnName("MaNV");
            entity.Property(e => e.TrangThai).HasMaxLength(50);

            entity.HasOne(d => d.MaLoaiDonNavigation).WithMany(p => p.Dons)
                .HasForeignKey(d => d.MaLoaiDon)
                .HasConstraintName("FK__Don__MaLoaiDon__59063A47");

            entity.HasOne(d => d.MaNvNavigation).WithMany(p => p.Dons)
                .HasForeignKey(d => d.MaNv)
                .HasConstraintName("FK__Don__MaNV__5812160E");
        });

        modelBuilder.Entity<HopDong>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__HopDong__3214EC077ABA3C2A");

            entity.ToTable("HopDong");

            entity.Property(e => e.LuongCoBan).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MaHd)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasComputedColumnSql("('HD'+right('0000'+CONVERT([varchar](4),[Id]),(4)))", true)
                .HasColumnName("MaHD");
            entity.Property(e => e.MaNv).HasColumnName("MaNV");
            entity.Property(e => e.NoiDung).HasMaxLength(200);
            entity.Property(e => e.TrangThai).HasMaxLength(50);

            entity.HasOne(d => d.MaNvNavigation).WithMany(p => p.HopDongs)
                .HasForeignKey(d => d.MaNv)
                .HasConstraintName("FK__HopDong__MaNV__5535A963");
        });

        modelBuilder.Entity<LoaiDon>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__LoaiDon__3214EC075974F5DD");

            entity.ToTable("LoaiDon");

            entity.Property(e => e.MoTa).HasMaxLength(200);
            entity.Property(e => e.TenLoaiDon).HasMaxLength(100);
        });

		modelBuilder.Entity<Luong>(entity =>
		{
			entity.HasKey(e => e.Id).HasName("PK__Luong__3214EC07597AD278");

			entity.ToTable("Luong");

			entity.Property(e => e.LuongCoBan).HasColumnType("decimal(18, 2)");
			entity.Property(e => e.MaNv).HasColumnName("MaNV");
			entity.Property(e => e.Phat).HasColumnType("decimal(18, 2)");
			entity.Property(e => e.PhuCap).HasColumnType("decimal(18, 2)");
			entity.Property(e => e.Thuong).HasColumnType("decimal(18, 2)");
			entity.Property(e => e.TongLuong).HasColumnType("decimal(18, 2)");
			entity.Property(e => e.UngLuong).HasColumnType("decimal(18, 2)");

			entity.Property(e => e.HSLuong).HasColumnType("float");  // <— THÊM DÒNG NÀY

			entity.HasOne(d => d.MaNvNavigation).WithMany(p => p.Luongs)
				.HasForeignKey(d => d.MaNv)
				.HasConstraintName("FK__Luong__MaNV__571DF1D5");
		});


		modelBuilder.Entity<NghiPhep>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__NghiPhep__3214EC077AB73299");

            entity.ToTable("NghiPhep");

            entity.Property(e => e.IdNv).HasColumnName("IdNV");

            entity.HasOne(d => d.IdNvNavigation).WithMany(p => p.NghiPheps)
                .HasForeignKey(d => d.IdNv)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NghiPhep_NhanVien");
        });

        modelBuilder.Entity<NghiThaiSan>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__NghiThai__3214EC07B1A106DD");

            entity.ToTable("NghiThaiSan");

            entity.Property(e => e.IdNv).HasColumnName("IdNV");
            entity.Property(e => e.NgayBd).HasColumnName("NgayBD");
            entity.Property(e => e.NgayKt).HasColumnName("NgayKT");
            entity.Property(e => e.TrangThai).HasMaxLength(50);

            entity.HasOne(d => d.IdNvNavigation).WithMany(p => p.NghiThaiSans)
                .HasForeignKey(d => d.IdNv)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NghiThaiSan_NhanVien");
        });

        modelBuilder.Entity<NhanVien>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__NhanVien__3214EC07E7C987D1");

            entity.ToTable("NhanVien");

            entity.Property(e => e.Cccd).HasColumnName("CCCD");
            entity.Property(e => e.DanToc).HasMaxLength(50);
            entity.Property(e => e.DiaChi).HasMaxLength(200);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.HoTen).HasMaxLength(100);
            entity.Property(e => e.MaNv)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasComputedColumnSql("('NV'+right('0000'+CONVERT([varchar](10),[Id]),(4)))", true)
                .HasColumnName("MaNV");
            entity.Property(e => e.NoiCap).HasMaxLength(255);
            entity.Property(e => e.QuocTich).HasMaxLength(50);
            entity.Property(e => e.Sdt)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("SDT");
            entity.Property(e => e.Tcn).HasColumnName("TCN");
            entity.Property(e => e.TonGiao).HasMaxLength(50);
            entity.Property(e => e.TthonNhan)
                .HasMaxLength(50)
                .HasColumnName("TTHonNhan");

            entity.HasOne(d => d.MaChucVuNavigation).WithMany(p => p.NhanViens)
                .HasForeignKey(d => d.MaChucVu)
                .HasConstraintName("FK__NhanVien__MaChuc__52593CB8");

            entity.HasOne(d => d.MaPhongBanNavigation).WithMany(p => p.NhanViens)
                .HasForeignKey(d => d.MaPhongBan)
                .HasConstraintName("FK__NhanVien__MaPhon__5165187F");
        });

        modelBuilder.Entity<PhongBan>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__PhongBan__3214EC0733736958");

            entity.ToTable("PhongBan");

            entity.Property(e => e.MaPhongBan)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasComputedColumnSql("('PB'+right('00'+CONVERT([varchar](10),[Id]),(2)))", true);
            entity.Property(e => e.MoTa).HasMaxLength(200);
            entity.Property(e => e.TenPhongBan).HasMaxLength(100);
        });

        modelBuilder.Entity<TaiKhoan>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TaiKhoan__3214EC07E2C5EB0A");

            entity.ToTable("TaiKhoan");

            entity.HasIndex(e => e.MaNv, "UQ__TaiKhoan__2725D70BEA997609").IsUnique();

            entity.Property(e => e.MaNv).HasColumnName("MaNV");
            entity.Property(e => e.MaTk)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasComputedColumnSql("('TK'+right('0000'+CONVERT([varchar](10),[Id]),(4)))", true)
                .HasColumnName("MaTK");
            entity.Property(e => e.MatKhau).HasMaxLength(200);
            entity.Property(e => e.Quyen).HasMaxLength(50);
            entity.Property(e => e.TenDn)
                .HasMaxLength(50)
                .HasColumnName("TenDN");

            entity.HasOne(d => d.MaNvNavigation).WithOne(p => p.TaiKhoan)
                .HasForeignKey<TaiKhoan>(d => d.MaNv)
                .HasConstraintName("FK__TaiKhoan__MaNV__534D60F1");
        });

        modelBuilder.Entity<TaiSan>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TaiSan__3214EC072DAC30BB");

            entity.ToTable("TaiSan");

            entity.Property(e => e.Loai).HasMaxLength(100);
            entity.Property(e => e.MaTs)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasComputedColumnSql("('TS'+right('0000'+CONVERT([varchar](10),[Id]),(4)))", true)
                .HasColumnName("MaTS");
            entity.Property(e => e.MoTa).HasMaxLength(200);
            entity.Property(e => e.TenTs)
                .HasMaxLength(100)
                .HasColumnName("TenTS");
            entity.Property(e => e.TrangThai).HasMaxLength(50);
        });

        modelBuilder.Entity<ThuongPhat>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__KhenThuo__3214EC074D916AAD");

            entity.ToTable("ThuongPhat");

            entity.Property(e => e.Loai).HasMaxLength(50);
            entity.Property(e => e.LyDo).HasMaxLength(200);
            entity.Property(e => e.MaNv).HasColumnName("MaNV");
            entity.Property(e => e.SoTien).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.MaNvNavigation).WithMany(p => p.ThuongPhats)
                .HasForeignKey(d => d.MaNv)
                .HasConstraintName("FK__KhenThuong__MaNV__5CD6CB2B");
        });

        modelBuilder.Entity<UngLuong>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__UngLuong__3214EC07AE061B00");

            entity.ToTable("UngLuong");

            entity.Property(e => e.MaNv).HasColumnName("MaNV");
            entity.Property(e => e.SoTien).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TrangThai).HasMaxLength(50);

            entity.HasOne(d => d.MaNvNavigation).WithMany(p => p.UngLuongs)
                .HasForeignKey(d => d.MaNv)
                .HasConstraintName("FK__UngLuong__MaNV__5629CD9C");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
