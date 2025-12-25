using System;
using System.Collections.Generic;

namespace QlyNhanSu.Models;

public partial class UngLuong
{
    public int Id { get; set; }

    public int? MaNv { get; set; }

    public DateOnly? NgayUng { get; set; }

    public decimal? SoTien { get; set; }

    public string? TrangThai { get; set; }

    public virtual NhanVien? MaNvNavigation { get; set; }
}
