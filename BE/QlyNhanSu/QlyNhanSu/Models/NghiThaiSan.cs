using System;
using System.Collections.Generic;

namespace QlyNhanSu.Models;

public partial class NghiThaiSan
{
    public int Id { get; set; }

    public DateOnly? NgayBd { get; set; }

    public DateOnly? NgayKt { get; set; }

    public DateOnly? NgaySinh { get; set; }

    public int? SoCon { get; set; }

    public string? TrangThai { get; set; }

    public int IdNv { get; set; }

    public virtual NhanVien IdNvNavigation { get; set; } = null!;
}
