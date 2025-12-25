using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QlyNhanSu.Models;
using QlyNhanSu.DTOs;
using BCrypt.Net;
using Microsoft.AspNetCore.Authorization;

namespace QlyNhanSu.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaiKhoansController : ControllerBase
    {
        private readonly QlyNhanSuContext _context;

        public TaiKhoansController(QlyNhanSuContext context)
        {
            _context = context;
        }

		[Authorize(Roles = "Admin")]
		[HttpGet("{id}")]
		public async Task<IActionResult> GetTaiKhoanWithNhanVienInfo(int id)
		{
			var taiKhoan = await _context.TaiKhoans
				.Include(t => t.MaNvNavigation)
				.Where(t => t.Id == id)
				.Select(t => new
				{
					t.Id,
					t.MaTk,
					t.TenDn,
					t.Quyen,
					HoTen = t.MaNvNavigation.HoTen,
					Email = t.MaNvNavigation.Email,
					Sdt = t.MaNvNavigation.Sdt
				})
				.FirstOrDefaultAsync();
			if (taiKhoan == null)
			{
				return NotFound();
			}
			return Ok(taiKhoan);
		}

		// PUT: api/TaiKhoans/ChangePassword/5
		[Authorize]
		[HttpPut("ChangePassword/{id}")]
		public async Task<IActionResult> ChangePassword(int id, ChangePasswordDTO changePasswordDto)
		{
			var taiKhoan = await _context.TaiKhoans.FindAsync(id);
			if (taiKhoan == null)
			{
				return NotFound("Tài khoản không tồn tại.");
			}
			// Kiểm tra mật khẩu cũ
			if (!BCrypt.Net.BCrypt.Verify(changePasswordDto.OldPassword, taiKhoan.MatKhau))
			{
				return BadRequest("Mật khẩu cũ không đúng.");
			}
			//kiểm tra mật khẩu mới không trùng mật khẩu cũ
			if (changePasswordDto.OldPassword == changePasswordDto.NewPassword)
			{
				return BadRequest("Mật khẩu mới không được trùng với mật khẩu cũ.");
			}
			// Cập nhật mật khẩu mới
			taiKhoan.MatKhau = BCrypt.Net.BCrypt.HashPassword(changePasswordDto.NewPassword);
			_context.Entry(taiKhoan).State = EntityState.Modified;
			try
			{
				await _context.SaveChangesAsync();
			}
			catch (DbUpdateConcurrencyException)
			{
				if (!TaiKhoanExists(id))
				{
					return NotFound();
				}
				else
				{
					throw;
				}
			}
			return NoContent();
		}

		// POST: api/TaiKhoans
		// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
		[Authorize(Roles = "Admin")]
		[HttpPost]
        public async Task<ActionResult<TaiKhoan>> PostTaiKhoan(CreatUseDTO taiKhoan)
        {
            //kiểm tra mật khẩu không để trống
            if (string.IsNullOrEmpty(taiKhoan.TenDn))
            {
				return BadRequest("Tên đăng nhập không được để trống.");
			}
			if (string.IsNullOrEmpty(taiKhoan.MatKhau))
			{
				return BadRequest("Mật khẩu không được để trống.");
			}
            if (string.IsNullOrEmpty(taiKhoan.Quyen))
            {
                return BadRequest("Vui lòng chọn quyền.");
            }
            if (string.IsNullOrEmpty(taiKhoan.HoTen))
			{
				return BadRequest("Họ tên không được để trống.");
			}

			var existingUser = await _context.TaiKhoans
				.FirstOrDefaultAsync(u => u.TenDn == taiKhoan.TenDn);

            using var Transaction = await _context.Database.BeginTransactionAsync();
			try
			{
				if (existingUser != null)
				{
					return BadRequest("Tên đăng nhập đã tồn tại.");
				}

				var newNhanVien = new NhanVien
				{
					HoTen = taiKhoan.HoTen,
					GioiTinh = taiKhoan.GioiTinh,
					Sdt = taiKhoan.SDT,
					Email = taiKhoan.Email,
					TrangThai = true 
				};
				_context.NhanViens.Add(newNhanVien);
				await _context.SaveChangesAsync();

				var newTaiKhoan = new TaiKhoan
				{
					TenDn = taiKhoan.TenDn,
					MatKhau = BCrypt.Net.BCrypt.HashPassword(taiKhoan.MatKhau),
					Quyen = taiKhoan.Quyen,
					MaNv = newNhanVien.Id
				};
				_context.TaiKhoans.Add(newTaiKhoan);
				await _context.SaveChangesAsync();

				var newBaoHiem = new BaoHiem
				{
					IdNv = newNhanVien.Id
				};
				_context.BaoHiems.Add(newBaoHiem);
				await _context.SaveChangesAsync();

				var newNghiPhep = new NghiPhep
				{
					IdNv = newNhanVien.Id,
					SoNgayNghi = 30,
					Nam = DateTime.Now.Year
				};
				_context.NghiPheps.Add(newNghiPhep);
				await _context.SaveChangesAsync();

				await Transaction.CommitAsync();
			}
			catch (Exception ex)
			{
				await Transaction.RollbackAsync();
				return StatusCode(500, "Đã xảy ra lỗi khi tạo tài khoản: " + ex.Message);
			}

			return Ok();
        }

		[Authorize(Roles = "Admin")]
		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateTaiKhoanInfo(int id, CreatUseDTO updateUserDto)
		{
			var taiKhoan = await _context.TaiKhoans
				.Include(t => t.MaNvNavigation)
				.FirstOrDefaultAsync(t => t.Id == id);

			if (taiKhoan == null)
				return NotFound("Tài khoản không tồn tại.");

			taiKhoan.TenDn = updateUserDto.TenDn;
			taiKhoan.Quyen = updateUserDto.Quyen;

			if (taiKhoan.MaNvNavigation != null)
			{
				taiKhoan.MaNvNavigation.HoTen = updateUserDto.HoTen;
				taiKhoan.MaNvNavigation.Email = updateUserDto.Email;
				taiKhoan.MaNvNavigation.Sdt = updateUserDto.SDT;
			}

			await _context.SaveChangesAsync();
			return Ok("Cập nhật thành công!");
		}

		//tìm kiếm theo họ tên hoặc tên đăng nhập
		[Authorize(Roles = "Admin")]
		[HttpGet("Search")]
		public async Task<IActionResult> SearchTaiKhoans(string query = "", int page = 1, int pageSize = 10)
		{
			if (page <= 0) page = 1;
			if (pageSize <= 0) pageSize = 10;

			query = query?.Trim().ToLower() ?? "";

			var taiKhoanQuery = _context.TaiKhoans
				.Include(t => t.MaNvNavigation)
				.Where(tk =>
					string.IsNullOrEmpty(query) ||
					tk.TenDn.ToLower().Contains(query) ||
					tk.MaNvNavigation.HoTen.ToLower().Contains(query)
				)
				.Select(tk => new
				{
					tk.Id,
					tk.MaTk,
					tk.TenDn,
					tk.Quyen,
					HoTen = tk.MaNvNavigation.HoTen,
				});

			var totalItems = await taiKhoanQuery.CountAsync();
			var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

			var data = await taiKhoanQuery
				.OrderBy(tk => tk.MaTk)
				.Skip((page - 1) * pageSize)
				.Take(pageSize)
				.ToListAsync();

			return Ok(new
			{
				data,
				pagination = new
				{
					page,
					pageSize,
					totalItems,
					totalPages
				}
			});
		}



		private bool TaiKhoanExists(int id)
        {
            return _context.TaiKhoans.Any(e => e.Id == id);
        }
    }
}
