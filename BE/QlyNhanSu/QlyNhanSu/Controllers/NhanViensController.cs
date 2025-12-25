using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QlyNhanSu.DTOs;
using QlyNhanSu.Models;

namespace QlyNhanSu.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NhanViensController : ControllerBase
    {
        private readonly QlyNhanSuContext _context;

        public NhanViensController(QlyNhanSuContext context)
        {
            _context = context;
        }

		// GET: api/NhanViens/5
		[Authorize]
		[HttpGet("{id}")]
        public async Task<ActionResult<NhanVien>> GetNhanVien(int id)
        {
            var nhanVien = await _context.NhanViens
                .Include(nv => nv.BaoHiems)
				.Include(nv => nv.MaChucVuNavigation)
                .Include(nv => nv.MaPhongBanNavigation)
                .Where(nv => nv.Id == id)
                .Select(nv => new
                {
                    nv.Id,
                    nv.MaNv,
					nv.HoTen,
					nv.NgaySinh,
					nv.GioiTinh,
					nv.DiaChi,
					nv.Sdt,
					nv.Email,
					nv.Cccd,
					nv.NgayCap,
					nv.NoiCap,
					nv.DanToc,
					nv.TonGiao,
					nv.QuocTich,
					nv.TthonNhan,
					nv.Tcn,
					nv.TrangThai,
					BaoHiem = nv.BaoHiems.Select(bh => new
					{
						bh.Id,
						bh.SoBhyt,
						bh.NoiCapBhyt,
						bh.NgayTgbhyt,
						bh.NgayKtbhyt,
						bh.SoBhxh,
						bh.NgayTgbhxh,
                        bh.NgayKtbhxh
					}),
					maCv = nv.MaChucVuNavigation == null ? (int?)null : nv.MaChucVuNavigation.Id,
					TenChucVu = nv.MaChucVuNavigation == null ? null : nv.MaChucVuNavigation.TenCv,

					maPb = nv.MaPhongBanNavigation == null ? (int?)null : nv.MaPhongBanNavigation.Id,
					TenPhongBan = nv.MaPhongBanNavigation == null ? null : nv.MaPhongBanNavigation.TenPhongBan

				})
                .FirstOrDefaultAsync();

            if (nhanVien == null)
            {
                return NotFound();
            }

            return Ok(nhanVien);
        }

		// PUT: api/NhanViens/5
		// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754

		//sửa thông tin nhân viên và bảng bảo hiểm theo EmployeeDetailDTO
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpPut("{id}")]
		public async Task<IActionResult> PutNhanVien(int id, EmployeeDetailDTO dto)
		{
			if (id != dto.Id)
				return BadRequest("ID không khớp.");

			var nv = await _context.NhanViens
				.Include(n => n.BaoHiems)
				.FirstOrDefaultAsync(n => n.Id == id);

			if (nv == null)
				return NotFound("Không tìm thấy nhân viên.");

			// Cập nhật thông tin nhân viên
			nv.HoTen = dto.HoTen;
			nv.NgaySinh = dto.NgaySinh;
			nv.GioiTinh = dto.GioiTinh;
			nv.DiaChi = dto.DiaChi;
			nv.Sdt = dto.Sdt;
			nv.Email = dto.Email;
			nv.Cccd = dto.Cccd;
			nv.NgayCap = dto.NgayCap;
			nv.NoiCap = dto.NoiCap;
			nv.DanToc = dto.DanToc;
			nv.TonGiao = dto.TonGiao;
			nv.QuocTich = dto.QuocTich;
			nv.TthonNhan = dto.TthonNhan;
			nv.Tcn = dto.Tcn;
			nv.MaPhongBan = dto.MaPb;
			nv.MaChucVu = dto.MaCv;

			// Cập nhật bảo hiểm (1 - 1)
			var bh = nv.BaoHiems.FirstOrDefault();
			if (bh != null)
			{
				bh.SoBhyt = dto.SoBhyt;
				bh.NoiCapBhyt = dto.NoiCapBhyt;
				bh.NgayTgbhyt = dto.NgayTgbhyt;
				bh.NgayKtbhyt = dto.NgayKtbhyt;
				bh.SoBhxh = dto.SoBhxh;
				bh.NoiCapBhyt = dto.NoiCapBhyt;
				bh.NgayTgbhxh = dto.NgayTgbhxh;
				bh.NgayKtbhxh = dto.NgayKtbhxh;
			}

			await _context.SaveChangesAsync();
			return NoContent();
		}


		[Authorize]
		[HttpGet("Search")]
		public async Task<IActionResult> SearchNhanViens(string query = "", string phongBan = "", string chucVu = "", string trangThai = "", int page = 1, int pageSize = 10)
		{
			if (page <= 0) page = 1;
			if (pageSize <= 0) pageSize = 10;

			query = query?.Trim().ToLower() ?? "";
			phongBan = phongBan?.Trim().ToLower() ?? "";
			chucVu = chucVu?.Trim().ToLower() ?? "";

			bool? trangThaiBool = null;
			if (trangThai == "1") trangThaiBool = true;
			if (trangThai == "0") trangThaiBool = false;

			var nhanViensQuery = _context.NhanViens
				.Include(t => t.MaChucVuNavigation)
				.Include(t => t.MaPhongBanNavigation)
				.Where(t =>
					(string.IsNullOrEmpty(query) ||
						t.MaNv.ToLower().Contains(query) ||
						t.HoTen.ToLower().Contains(query))

						&& (string.IsNullOrEmpty(phongBan) || t.MaPhongBan.ToString() == phongBan)

						&& (string.IsNullOrEmpty(chucVu) || t.MaChucVu.ToString() == chucVu)

						&& (trangThaiBool == null || t.TrangThai == trangThaiBool)
				)
				.Select(t => new
				{
					t.Id,
					t.MaNv,
					t.HoTen,
					t.GioiTinh,
					PhongBan = t.MaPhongBanNavigation.TenPhongBan,
					ChucVu = t.MaChucVuNavigation.TenCv,
					t.TrangThai
				});

			var totalItems = await nhanViensQuery.CountAsync();
			var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

			var data = await nhanViensQuery
				.OrderBy(t => t.MaNv)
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

		// put nhân viên đổi trạng thái nghỉ việc
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpPut("NghiViec/{id}")]
		public async Task<IActionResult> NghiViec(int id)
		{
			var nhanvien = await _context.NhanViens.FindAsync(id);
			if (nhanvien == null)
			{
				return NotFound();
			}
			nhanvien.TrangThai = false;
			_context.Entry(nhanvien).State = EntityState.Modified;
			try
			{
				await _context.SaveChangesAsync();
			}
			catch (DbUpdateConcurrencyException)
			{
				if (!NhanVienExists(id))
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

		private bool NhanVienExists(int id)
        {
            return _context.NhanViens.Any(e => e.Id == id);
        }
    }
}
