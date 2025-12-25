using System;
using System.Collections.Generic;

namespace QlyNhanSu.Models;

public partial class PhongBan
{
    public int Id { get; set; }

    public string? MaPhongBan { get; set; }

    public string? TenPhongBan { get; set; }

    public string? MoTa { get; set; }

    public virtual ICollection<NhanVien> NhanViens { get; set; } = new List<NhanVien>();
}
