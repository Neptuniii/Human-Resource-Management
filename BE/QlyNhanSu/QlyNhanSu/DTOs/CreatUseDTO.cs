namespace QlyNhanSu.DTOs
{
	public class CreatUseDTO
	{
		public string? TenDn { get; set; }
		public string? MatKhau { get; set; } = "12345678";
		public string? Quyen { get; set; }  // nhận quyền từ dropdown FE
		public string? HoTen { get; set; }  // tạo nhân viên tự động
		public bool? GioiTinh { get; set; }
		public string? SDT { get; set; }    
		public string? Email { get; set; }
	}
}
