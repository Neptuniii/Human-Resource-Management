using System;
using System.Collections.Generic;

namespace QlyNhanSu.Models;

public partial class HopDong
{
    public int Id { get; set; }

    public DateOnly? NgayBatDau { get; set; }

    public DateOnly? NgayKetThuc { get; set; }

    public DateOnly? NgayKy { get; set; }

    public string? NoiDung { get; set; }

    public int? MaNv { get; set; }

    public decimal? LuongCoBan { get; set; }

    public string? TrangThai { get; set; }

    public string? MaHd { get; set; }

    public virtual NhanVien? MaNvNavigation { get; set; }
}
