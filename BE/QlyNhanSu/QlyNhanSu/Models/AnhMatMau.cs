using System;
using System.Collections.Generic;

namespace QlyNhanSu.Models;

public partial class AnhMatMau
{
    public int Id { get; set; }

    public int IdNv { get; set; }

    public string Path { get; set; } = null!;

    public virtual NhanVien IdNvNavigation { get; set; } = null!;
}
