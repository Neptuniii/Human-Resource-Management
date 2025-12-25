using System;
using System.Collections.Generic;

namespace QlyNhanSu.Models;

public partial class ChamCong
{
    public int Id { get; set; }

    public int? MaNv { get; set; }

    public DateOnly? Ngay { get; set; }

    public TimeOnly? GioVao { get; set; }

    public TimeOnly? GioRa { get; set; }

    public bool? DiMuon { get; set; }

    public bool? VeSom { get; set; }

    public virtual NhanVien? MaNvNavigation { get; set; }
}
