using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QlyNhanSu.Models;

namespace QlyNhanSu.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DonsController : ControllerBase
    {
        private readonly QlyNhanSuContext _context;

        public DonsController(QlyNhanSuContext context)
        {
            _context = context;
        }

        // GET: api/Dons
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Don>>> GetDons()
        {
            return await _context.Dons.ToListAsync();
        }

        // GET: api/Dons/5
        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<Don>> GetDon(int id)
        {
			var don = await _context.Dons
				.Include(d => d.MaNvNavigation)
				.Include(d => d.MaLoaiDonNavigation)
				.Where(d => d.Id == id)
				.Select(d => new
				{
					d.Id,
					d.MaDon,
					d.NgayTao,
					d.NgayBatDau,
					d.NgayKetThuc,
					d.LyDo,
					d.TrangThai,
					LoaiDon = d.MaLoaiDonNavigation.TenLoaiDon,
					IdNV = d.MaNv,
					CodeNV = d.MaNvNavigation.MaNv,
					HoTen = d.MaNvNavigation.HoTen,
				})
				.FirstOrDefaultAsync();

			if (don == null)
			{
				return NotFound();
			}
			return Ok(don);
		}

        // PUT: api/Dons/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDon(int id, Don don)
        {
            if (id != don.Id)
            {
                return BadRequest();
            }

            _context.Entry(don).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DonExists(id))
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

        // POST: api/Dons
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [Authorize]
		[HttpPost]
		public async Task<ActionResult<Don>> PostDon(Don don)
		{
			// Gán trạng thái mặc định
			don.TrangThai = "Chờ duyệt";

			// Ngày tạo đơn (nếu bạn muốn tự set)
			don.NgayTao = DateOnly.FromDateTime(DateTime.Now);

			_context.Dons.Add(don);
			await _context.SaveChangesAsync();

			return CreatedAtAction("GetDon", new { id = don.Id }, don);
		}


		[Authorize]
		[HttpGet("Search")]
		public async Task<IActionResult> SearchDons(string query = "", string loaiDon = "", string trangThai = "", int page = 1, int pageSize = 10)
		{
			if (page <= 0) page = 1;
			if (pageSize <= 0) pageSize = 10;

			query = query?.Trim().ToLower() ?? "";
			loaiDon = loaiDon?.Trim().ToLower() ?? "";
			trangThai = trangThai?.Trim().ToLower() ?? "";

			var role = User.FindFirst(ClaimTypes.Role)?.Value;
			var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

			int? filterNV = null;

			if (role == "NhanVien" && int.TryParse(userId, out int nvId))
			{
				filterNV = nvId;
			}

			var donsQuery = _context.Dons
				.Include(t => t.MaNvNavigation)
				.Include(t => t.MaLoaiDonNavigation)
				.Where(t =>
					(filterNV == null || t.MaNv == filterNV)

					&&
					(string.IsNullOrEmpty(query) ||
						(t.MaDon != null && t.MaDon.ToLower().Contains(query)) ||
						(t.MaNvNavigation != null && t.MaNvNavigation.HoTen.ToLower().Contains(query))
					)
					&&
					(string.IsNullOrEmpty(loaiDon) ||
						(t.MaLoaiDonNavigation != null &&
						 t.MaLoaiDonNavigation.TenLoaiDon.ToLower().Contains(loaiDon))
					)
					&&
					(string.IsNullOrEmpty(trangThai) ||
						(t.TrangThai != null && t.TrangThai.ToLower() == trangThai)
					)
				)
				.Select(t => new
				{
					t.Id,
					t.MaDon,
					NhanVien = t.MaNvNavigation != null ? t.MaNvNavigation.HoTen : null,
					LoaiDon = t.MaLoaiDonNavigation != null ? t.MaLoaiDonNavigation.TenLoaiDon : null,
					t.NgayTao,
					t.TrangThai
				});

			var totalItems = await donsQuery.CountAsync();
			var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

			var data = await donsQuery
				.OrderBy(t => t.Id)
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


		// DELETE: api/Dons/5
		[Authorize]
		[HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDon(int id)
        {
            var don = await _context.Dons.FindAsync(id);
            if (don == null)
            {
                return NotFound();
            }

            _context.Dons.Remove(don);
            await _context.SaveChangesAsync();

            return NoContent();
        }

		//put đồng ý dơn, kiểm tra loại đoan là nghỉ phép ở bảng loại đơn thì tính số ngày nghỉ cho nhân viên và trừ vào bảng nghỉ phép của nhân viên
		//put api/Dons/Approve/5
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpPut("Approve/{id}")]
		public async Task<IActionResult> ApproveDon(int id)
		{
			// Lấy đơn
			var don = await _context.Dons
				.Include(d => d.MaLoaiDonNavigation)
				.FirstOrDefaultAsync(d => d.Id == id);

			if (don == null)
				return NotFound("Không tìm thấy đơn.");

			// Kiểm tra loại đơn
			var loai = don.MaLoaiDonNavigation?.TenLoaiDon?.Trim().ToLower();

			if (loai == "nghỉ phép" || loai == "nghi phep")
			{
				if (don.NgayBatDau == null || don.NgayKetThuc == null)
					return BadRequest("Thiếu ngày bắt đầu hoặc kết thúc.");

				// Tính số ngày nghỉ
				int soNgayNghi = (don.NgayKetThuc.Value.DayNumber - don.NgayBatDau.Value.DayNumber) + 1;

				if (soNgayNghi < 1) soNgayNghi = 1;

				int nam = don.NgayTao?.Year ?? DateTime.Now.Year;

				// Lấy dữ liệu nghỉ phép của nhân viên theo năm
				var nghiPhep = await _context.NghiPheps
					.FirstOrDefaultAsync(x => x.IdNv == don.MaNv && x.Nam == nam);

				if (nghiPhep == null)
					return BadRequest($"Nhân viên chưa được khởi tạo số ngày phép cho năm {nam}.");

				if (nghiPhep.SoNgayNghi < soNgayNghi)
					return BadRequest($"Không đủ ngày phép. Còn: {nghiPhep.SoNgayNghi}, yêu cầu: {soNgayNghi}");

				// Trừ số ngày phép
				nghiPhep.SoNgayNghi -= soNgayNghi;
				_context.Entry(nghiPhep).State = EntityState.Modified;
			}

			// Cập nhật trạng thái đơn
			don.TrangThai = "Đã duyệt";
			_context.Entry(don).State = EntityState.Modified;

			await _context.SaveChangesAsync();

			return Ok("Duyệt đơn thành công.");
		}


		//put api/Dons/Reject/5
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpPut("Reject/{id}")]
		public async Task<IActionResult> RejectDon(int id)
		{
			var don = await _context.Dons.FindAsync(id);
			if (don == null)
			{
				return NotFound();
			}
			don.TrangThai = "Từ chối";
			_context.Entry(don).State = EntityState.Modified;
			try
			{
				await _context.SaveChangesAsync();
			}
			catch (DbUpdateConcurrencyException)
			{
				if (!DonExists(id))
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

		private bool DonExists(int id)
        {
            return _context.Dons.Any(e => e.Id == id);
        }
    }
}
