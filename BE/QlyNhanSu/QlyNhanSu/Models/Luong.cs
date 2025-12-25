using System;
using System.Collections.Generic;

namespace QlyNhanSu.Models;

public partial class Luong
{
    public int Id { get; set; }

    public int? MaNv { get; set; }

    public int? Thang { get; set; }

    public int? Nam { get; set; }

    public decimal? LuongCoBan { get; set; }
	public double? HSLuong { get; set; }

	public decimal? PhuCap { get; set; }

    public decimal? Thuong { get; set; }

    public decimal? Phat { get; set; }

    public decimal? UngLuong { get; set; }

    public decimal? TongLuong { get; set; }

    public virtual NhanVien? MaNvNavigation { get; set; }
}
