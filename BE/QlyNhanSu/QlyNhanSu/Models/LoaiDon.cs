using System;
using System.Collections.Generic;

namespace QlyNhanSu.Models;

public partial class LoaiDon
{
    public int Id { get; set; }

    public string? TenLoaiDon { get; set; }

    public string? MoTa { get; set; }

    public virtual ICollection<Don> Dons { get; set; } = new List<Don>();
}
