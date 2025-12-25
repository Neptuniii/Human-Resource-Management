using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QlyNhanSu.DTOs;
using QlyNhanSu.Services;

namespace QlyNhanSu.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
		// viết api đăng nhập sử dụng JwtService để kiểm tra đăng nhập và trả về token JWT, id, role, họ tên nếu đăng nhập thành công
		private readonly JwtService _jwtService;
		public AuthController(JwtService jwtService)
		{
			_jwtService = jwtService;
		}
		[HttpPost("login")]
		public async Task<IActionResult> Login([FromBody] LoginDTO loginDto)
		{
			var taiKhoan = await _jwtService.LoginAsync(loginDto.Code, loginDto.Password);
			if (taiKhoan == null)
			{
				return Unauthorized("Tên đăng nhập hoặc mật khẩu không đúng.");
			}
			var token = _jwtService.GenerateToken(
				taiKhoan.Id,
				taiKhoan.Quyen,
				taiKhoan.TenDn,
				taiKhoan.MaNvNavigation.HoTen);
			return Ok(new
			{
				Token = token,
				Id = taiKhoan.Id,
				Role = taiKhoan.Quyen,
				FullName = taiKhoan.MaNvNavigation.HoTen
			});
		}
	}
}
