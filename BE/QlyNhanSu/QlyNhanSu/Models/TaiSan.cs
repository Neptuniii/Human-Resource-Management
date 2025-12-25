using System;
using System.Collections.Generic;

namespace QlyNhanSu.Models;

public partial class TaiSan
{
    public int Id { get; set; }

    public string? MaTs { get; set; }

    public string? TenTs { get; set; }

    public string? Loai { get; set; }

    public string? MoTa { get; set; }

	public string? TrangThai { get; set; } = "Trong kho";

	public virtual ICollection<CapPhatTaiSan> CapPhatTaiSans { get; set; } = new List<CapPhatTaiSan>();
}
