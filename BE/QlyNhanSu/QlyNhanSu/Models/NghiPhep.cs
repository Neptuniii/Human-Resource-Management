using System;
using System.Collections.Generic;

namespace QlyNhanSu.Models;

public partial class NghiPhep
{
    public int Id { get; set; }

    public int? Nam { get; set; }

    public int? SoNgayNghi { get; set; }

    public int IdNv { get; set; }

    public virtual NhanVien IdNvNavigation { get; set; } = null!;
}
