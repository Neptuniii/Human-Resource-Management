namespace QlyNhanSu.DTOs
{
	public class AllocateAssetDTO
	{
		public int? MaTs { get; set; }
		public int? MaNv { get; set; }
		public DateOnly? NgayCap { get; set; }
		public string? LyDoBangiao { get; set; }
		public string? TrangThai { get; set; } = "Đang sử dụng";
	}
}
