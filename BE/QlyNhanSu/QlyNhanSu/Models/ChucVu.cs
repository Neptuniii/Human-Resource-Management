using System;
using System.Collections.Generic;

namespace QlyNhanSu.Models;

public partial class ChucVu
{
    public int Id { get; set; }

    public string? MaCv { get; set; }

    public string? TenCv { get; set; }

    public double? HeSoLuong { get; set; }

    public virtual ICollection<NhanVien> NhanViens { get; set; } = new List<NhanVien>();
}
