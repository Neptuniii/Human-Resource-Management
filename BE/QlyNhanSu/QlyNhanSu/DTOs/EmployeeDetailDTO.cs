namespace QlyNhanSu.DTOs
{
	public class EmployeeDetailDTO
	{
		// Thông tin nhân viên
		public int Id { get; set; }

		public string? MaNv { get; set; }

		public string? HoTen { get; set; }

		public DateOnly? NgaySinh { get; set; }

		public bool? GioiTinh { get; set; }

		public string? DiaChi { get; set; }

		public string? Sdt { get; set; }

		public string? Email { get; set; }

		public int? Cccd { get; set; }

		public DateOnly? NgayCap { get; set; }

		public string? NoiCap { get; set; }

		public string? DanToc { get; set; }

		public string? TonGiao { get; set; }

		public string? QuocTich { get; set; }

		public string? TthonNhan { get; set; }

		public int? Tcn { get; set; }

		// Phòng ban + Chức vụ (nếu cần)
		public int? MaCv { get; set; }
		public int? MaPb { get; set; }

		// Thông tin bảo hiểm (1 - 1)
		public int IdBH { get; set; }

		public int? SoBhyt { get; set; }

		public string? NoiCapBhyt { get; set; }

		public DateOnly? NgayTgbhyt { get; set; }

		public DateOnly? NgayKtbhyt { get; set; }

		public int? SoBhxh { get; set; }

		public DateOnly? NgayTgbhxh { get; set; }

		public DateOnly? NgayKtbhxh { get; set; }
	}

}
