using System;
using System.Collections.Generic;

namespace QlyNhanSu.Models;

public partial class ThuongPhat
{
    public int Id { get; set; }

    public int? MaNv { get; set; }

    public DateOnly? Ngay { get; set; }

    public string? LyDo { get; set; }

    public decimal? SoTien { get; set; }

    public string? Loai { get; set; }

    public virtual NhanVien? MaNvNavigation { get; set; }
}
