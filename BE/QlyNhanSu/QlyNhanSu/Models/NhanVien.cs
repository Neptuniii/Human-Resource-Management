using System;
using System.Collections.Generic;

namespace QlyNhanSu.Models;

public partial class NhanVien
{
    public int Id { get; set; }

    public string? MaNv { get; set; }

    public string? HoTen { get; set; }

    public DateOnly? NgaySinh { get; set; }

    public bool? GioiTinh { get; set; }

    public string? DiaChi { get; set; }

    public string? Sdt { get; set; }

    public string? Email { get; set; }

    public int? MaPhongBan { get; set; }

    public int? MaChucVu { get; set; }

    public bool? TrangThai { get; set; }

    public int? Cccd { get; set; }

    public DateOnly? NgayCap { get; set; }

    public string? NoiCap { get; set; }

    public string? DanToc { get; set; }

    public string? TonGiao { get; set; }

    public string? QuocTich { get; set; }

    public string? TthonNhan { get; set; }

    public int? Tcn { get; set; }

    public virtual ICollection<AnhMatMau> AnhMatMaus { get; set; } = new List<AnhMatMau>();

    public virtual ICollection<BaoHiem> BaoHiems { get; set; } = new List<BaoHiem>();

    public virtual ICollection<CapPhatTaiSan> CapPhatTaiSans { get; set; } = new List<CapPhatTaiSan>();

    public virtual ICollection<ChamCong> ChamCongs { get; set; } = new List<ChamCong>();

    public virtual ICollection<Don> Dons { get; set; } = new List<Don>();

    public virtual ICollection<HopDong> HopDongs { get; set; } = new List<HopDong>();

    public virtual ICollection<Luong> Luongs { get; set; } = new List<Luong>();

    public virtual ChucVu? MaChucVuNavigation { get; set; }

    public virtual PhongBan? MaPhongBanNavigation { get; set; }

    public virtual ICollection<NghiPhep> NghiPheps { get; set; } = new List<NghiPhep>();

    public virtual ICollection<NghiThaiSan> NghiThaiSans { get; set; } = new List<NghiThaiSan>();

    public virtual TaiKhoan? TaiKhoan { get; set; }

    public virtual ICollection<ThuongPhat> ThuongPhats { get; set; } = new List<ThuongPhat>();

    public virtual ICollection<UngLuong> UngLuongs { get; set; } = new List<UngLuong>();
}
