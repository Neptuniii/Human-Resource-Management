using System;
using System.Collections.Generic;

namespace QlyNhanSu.Models;

public partial class BaoHiem
{
    public int Id { get; set; }

    public int? SoBhyt { get; set; }

    public string? NoiCapBhyt { get; set; }

    public DateOnly? NgayTgbhyt { get; set; }

    public DateOnly? NgayKtbhyt { get; set; }

    public int? SoBhxh { get; set; }

    public DateOnly? NgayTgbhxh { get; set; }

    public DateOnly? NgayKtbhxh { get; set; }

    public int IdNv { get; set; }

    public virtual NhanVien IdNvNavigation { get; set; } = null!;
}
