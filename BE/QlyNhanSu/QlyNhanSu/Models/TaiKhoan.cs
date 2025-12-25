using System;
using System.Collections.Generic;

namespace QlyNhanSu.Models;

public partial class TaiKhoan
{
    public int Id { get; set; }

    public string? MaTk { get; set; }

    public int? MaNv { get; set; }

    public string? TenDn { get; set; }

    public string? MatKhau { get; set; }

    public string? Quyen { get; set; }

    public virtual NhanVien? MaNvNavigation { get; set; }
}
