using System;
using System.Collections.Generic;
using System.Linq;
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
    public class UngLuongsController : ControllerBase
    {
        private readonly QlyNhanSuContext _context;

        public UngLuongsController(QlyNhanSuContext context)
        {
            _context = context;
        }

		// GET: api/UngLuongs
		[Authorize]
		[HttpGet]
        public async Task<ActionResult<IEnumerable<UngLuong>>> GetUngLuongs()
        {
            return await _context.UngLuongs.ToListAsync();
        }

		// GET: api/UngLuongs/5
		[Authorize]
		[HttpGet("{id}")]
        public async Task<ActionResult<UngLuong>> GetUngLuong(int id)
        {
            var ungLuong = await _context.UngLuongs.FindAsync(id);

            if (ungLuong == null)
            {
                return NotFound();
            }

            return ungLuong;
        }

		// PUT: api/UngLuongs/5
		// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
		[Authorize]
		[HttpPut("{id}")]
        public async Task<IActionResult> PutUngLuong(int id, UngLuong ungLuong)
        {
            if (id != ungLuong.Id)
            {
                return BadRequest();
            }

            _context.Entry(ungLuong).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UngLuongExists(id))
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

		// POST: api/UngLuongs
		// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
		[Authorize]
		[HttpPost]
		public async Task<ActionResult<UngLuong>> PostUngLuong(UngLuong ungLuong)
		{
			if (ungLuong == null)
				return BadRequest("Dữ liệu không hợp lệ.");

			if (ungLuong.SoTien <= 0)
				return BadRequest("Số tiền ứng phải lớn hơn 0.");

			// Trạng thái mặc định
			ungLuong.TrangThai = "Chờ duyệt";

			// Ngày ứng luôn theo hệ thống (không cho client tự nhập)
			ungLuong.NgayUng = DateOnly.FromDateTime(DateTime.Now);

			var now = DateTime.Now;
			var currentMonth = now.Month;
			var currentYear = now.Year;

			// Kiểm tra nhân viên tồn tại
			var nhanVien = await _context.TaiKhoans
				.FirstOrDefaultAsync(x => x.MaNv == ungLuong.MaNv);

			if (nhanVien == null)
				return BadRequest("Nhân viên không tồn tại.");

			// Lấy các bản ứng trong tháng
			var existing = await _context.UngLuongs
				.Where(u => u.MaNv == ungLuong.MaNv &&
							u.NgayUng.HasValue &&
							u.NgayUng.Value.Month == currentMonth &&
							u.NgayUng.Value.Year == currentYear)
				.ToListAsync();

			// Không cho ứng nhiều lần trong 1 tháng
			if (existing.Any(u => u.TrangThai != "Từ chối"))
			{
				return BadRequest("Nhân viên đã ứng lương trong tháng này.");
			}

			_context.UngLuongs.Add(ungLuong);
			await _context.SaveChangesAsync();

			return CreatedAtAction("GetUngLuong", new { id = ungLuong.Id }, ungLuong);
		}



		// DELETE: api/UngLuongs/5
		[Authorize]
		[HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUngLuong(int id)
        {
            var ungLuong = await _context.UngLuongs.FindAsync(id);
            if (ungLuong == null)
            {
                return NotFound();
            }

            _context.UngLuongs.Remove(ungLuong);
            await _context.SaveChangesAsync();

            return NoContent();
        }

		[Authorize]
		[HttpGet("Search")]
		public async Task<IActionResult> SearchUngLuongs(
			string query = "", int? month = null, int? year = null,
			string status = "", int page = 1, int pageSize = 10)
		{
			query = query?.Trim().ToLower() ?? "";
			status = status?.Trim().ToLower() ?? "";

			var ungLuongQuery = _context.UngLuongs
				.Include(c => c.MaNvNavigation)
				.Where(c =>
					(string.IsNullOrEmpty(query) ||
					 c.MaNvNavigation.HoTen.ToLower().Contains(query) ||
					 c.MaNvNavigation.MaNv.ToLower().Contains(query))
					&&
					(!month.HasValue || (c.NgayUng.HasValue && c.NgayUng.Value.Month == month.Value))
					&&
					(!year.HasValue || (c.NgayUng.HasValue && c.NgayUng.Value.Year == year.Value))
					&&
					(string.IsNullOrEmpty(status) || c.TrangThai.ToLower() == status)
				);

			var totalItems = await ungLuongQuery.CountAsync();
			var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

			var data = await ungLuongQuery
				.OrderByDescending(c => c.NgayUng)
				.Skip((page - 1) * pageSize)
				.Take(pageSize)
				.Select(c => new {
					c.Id,
					c.MaNv,
					HoTen = c.MaNvNavigation.HoTen,
					MaNvCode = c.MaNvNavigation.MaNv,
					c.SoTien,
					c.NgayUng,
					c.TrangThai
				})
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

		// put api/UngLuongs/Approve/5
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpPut("Approve/{id}")]
		public async Task<IActionResult> ApproveUngLuong(int id)
		{
			var ungLuong = await _context.UngLuongs.FindAsync(id);
			if (ungLuong == null)
			{
				return NotFound();
			}
			ungLuong.TrangThai = "Đã duyệt";
			_context.Entry(ungLuong).State = EntityState.Modified;
			try
			{
				await _context.SaveChangesAsync();
			}
			catch (DbUpdateConcurrencyException)
			{
				if (!UngLuongExists(id))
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
		// put api/UngLuongs/Reject/5
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpPut("Reject/{id}")]
		public async Task<IActionResult> RejectUngLuong(int id)
		{
			var ungLuong = await _context.UngLuongs.FindAsync(id);
			if (ungLuong == null)
			{
				return NotFound();
			}
			ungLuong.TrangThai = "Từ chối";
			_context.Entry(ungLuong).State = EntityState.Modified;
			try
			{
				await _context.SaveChangesAsync();
			}
			catch (DbUpdateConcurrencyException)
			{
				if (!UngLuongExists(id))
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

		private bool UngLuongExists(int id)
        {
            return _context.UngLuongs.Any(e => e.Id == id);
        }
    }
}
