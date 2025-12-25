using System;
using System.Collections.Generic;

namespace QlyNhanSu.Models;

public partial class CapPhatTaiSan
{
    public int Id { get; set; }

    public int? MaNv { get; set; }

    public int? MaTs { get; set; }

    public DateOnly? NgayCap { get; set; }

    public DateOnly? NgayTra { get; set; }

    public string? LyDoCapPhat { get; set; }

    public string? LyDoThuHoi { get; set; }

    public string? TrangThai { get; set; }

    public virtual NhanVien? MaNvNavigation { get; set; }

    public virtual TaiSan? MaTsNavigation { get; set; }
}
