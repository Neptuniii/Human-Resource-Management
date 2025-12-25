using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using QlyNhanSu.Models;
using QlyNhanSu.Setting;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace QlyNhanSu.Services
{
	public class JwtService
	{
		// viết hàm kiểm tra đăng nhập, nếu đúng trả về đối tượng tài khoản, sai trả về null. Tạo hàm GenerateToken để tạo token JWT cho tài khoản đó với các thông tin id, role, họ tên theo key trong appsettings.json
		private readonly QlyNhanSuContext _context;
		private readonly JwtSettings _jwtSettings;
		public JwtService(QlyNhanSuContext context, IOptions<JwtSettings> jwtSettings)
		{
			_context = context;
			_jwtSettings = jwtSettings.Value;
		}
		public async Task<TaiKhoan?> LoginAsync(string tenDn, string matKhau)
		{
			var taiKhoan = await _context.TaiKhoans
				.Include(t => t.MaNvNavigation)
				.FirstOrDefaultAsync(t => t.TenDn == tenDn);
			if (taiKhoan == null)
			{
				return null;
			}

			if (taiKhoan.MaNvNavigation.TrangThai == false)
			{
				// Return null instead of ObjectResult to match the method's return type
				return null;
			}

			// kiểm tra mật khẩu
			bool isPasswordValid = BCrypt.Net.BCrypt.Verify(matKhau, taiKhoan.MatKhau);
			if (!isPasswordValid)
			{
				return null;
			}
			return taiKhoan;
		}
		public string GenerateToken(int id, string role, string tenDn, string hoTen)
		{
			var tokenHandler = new JwtSecurityTokenHandler();
			var key = Encoding.UTF8.GetBytes(_jwtSettings.Key);
			var tokenDescriptor = new SecurityTokenDescriptor
			{
				Subject = new ClaimsIdentity(new[]
				{
					new Claim(ClaimTypes.NameIdentifier, id.ToString()),
					new Claim(ClaimTypes.Role, role),
					new Claim("TenDn", tenDn),
					new Claim("HoTen", hoTen)
				}),
				Expires = DateTime.UtcNow.AddHours(2),
				Issuer = _jwtSettings.Issuer,
				Audience = _jwtSettings.Audience,
				SigningCredentials = new SigningCredentials(
					new SymmetricSecurityKey(key),
					SecurityAlgorithms.HmacSha256Signature)
			};
			var token = tokenHandler.CreateToken(tokenDescriptor);
			return tokenHandler.WriteToken(token);
		

		}
	}
}
