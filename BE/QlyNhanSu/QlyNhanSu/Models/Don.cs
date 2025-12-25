using System;
using System.Collections.Generic;

namespace QlyNhanSu.Models;

public partial class Don
{
    public int Id { get; set; }

    public string? MaDon { get; set; }

    public int? MaNv { get; set; }

    public int? MaLoaiDon { get; set; }

    public string? LyDo { get; set; }

    public DateOnly? NgayTao { get; set; }

    public DateOnly? NgayBatDau { get; set; }

    public DateOnly? NgayKetThuc { get; set; }

    public string? TrangThai { get; set; }

    public virtual LoaiDon? MaLoaiDonNavigation { get; set; }

    public virtual NhanVien? MaNvNavigation { get; set; }
}
