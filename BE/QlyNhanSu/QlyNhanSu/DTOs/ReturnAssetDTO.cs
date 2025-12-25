namespace QlyNhanSu.DTOs
{
	public class ReturnAssetDTO
	{
		public DateOnly? NgayTra { get; set; }
		public string? LyDoThuHoi { get; set; }
		public string? TrangThai { get; set; } = "Đã bàn giao";
	}
}
