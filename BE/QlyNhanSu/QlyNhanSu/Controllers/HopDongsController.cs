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
    public class HopDongsController : ControllerBase
    {
        private readonly QlyNhanSuContext _context;

        public HopDongsController(QlyNhanSuContext context)
        {
            _context = context;
        }

		// GET: api/HopDongs
		[Authorize]
		[HttpGet]
        public async Task<ActionResult<IEnumerable<HopDong>>> GetHopDongs()
        {
            return await _context.HopDongs.ToListAsync();
        }

		// GET: api/HopDongs/5
		[Authorize]
		[HttpGet("{id}")]
        public async Task<ActionResult<HopDong>> GetHopDong(int id)
        {
            var hopDong = await _context.HopDongs
                .Include(hd => hd.MaNvNavigation)
                .Where(hd => hd.Id == id)
                .Select(hd => new
				{
					hd.Id,
					hd.NgayBatDau,
					hd.NgayKetThuc,
					hd.NgayKy,
					hd.NoiDung,
					hd.LuongCoBan,
					hd.TrangThai,
					IdNV = hd.MaNv,
					MaNV = hd.MaNvNavigation.MaNv,
					HoTen = hd.MaNvNavigation.HoTen,
				})
				.FirstOrDefaultAsync();

			if (hopDong == null)
			{
				return NotFound();
			}
			return Ok(hopDong);
		}

		// PUT: api/HopDongs/5
		// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpPut("{id}")]
        public async Task<IActionResult> PutHopDong(int id, HopDong hopDong)
        {
            if (id != hopDong.Id)
            {
                return BadRequest();
            }

            _context.Entry(hopDong).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!HopDongExists(id))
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

		// POST: api/HopDongs
		// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpPost]
        public async Task<ActionResult<HopDong>> PostHopDong(HopDong hopDong)
        {
            _context.HopDongs.Add(hopDong);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetHopDong", new { id = hopDong.Id }, hopDong);
        }

		[Authorize]
		[HttpGet("Search")]
		public async Task<IActionResult> SearchHopDongs(string query = "", int page = 1, int pageSize = 10)
		{
			if (page <= 0) page = 1;
			if (pageSize <= 0) pageSize = 10;

			query = query?.Trim().ToLower() ?? "";

			// 👉 Lấy role & id từ JWT
			var role = User.FindFirst(ClaimTypes.Role)?.Value;
			var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

			int? filterNV = null;

			if (role == "NhanVien" && int.TryParse(userId, out int nvId))
			{
				filterNV = nvId;
			}

			var hopDongQuery = _context.HopDongs
				.Include(hd => hd.MaNvNavigation)
				.Where(hd =>
					(filterNV == null || hd.MaNv == filterNV)

					&& (
						string.IsNullOrEmpty(query) ||
						hd.MaNvNavigation.HoTen.ToLower().Contains(query)
					)
				)
				.Select(hd => new
				{
					hd.Id,
					hd.NgayBatDau,
					hd.NgayKetThuc,
					hd.TrangThai,
					HoTen = hd.MaNvNavigation.HoTen
				});

			var totalItems = await hopDongQuery.CountAsync();
			var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

			var data = await hopDongQuery
				.OrderBy(hd => hd.Id)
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

		// kết thúc hợp đồng và cập nhật trạng thái hợp đồng thành "chấm dứt" và trạng thái nhân viên thành "nghỉ việc"
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpPut("KetThucHopDong/{id}")]
		public async Task<IActionResult> KetThucHopDong(int id)
		{
			var hopDong = await _context.HopDongs.FindAsync(id);
			if (hopDong == null)
			{
				return NotFound();
			}
			hopDong.TrangThai = "Chấm dứt";
			var nhanVien = await _context.NhanViens.FindAsync(hopDong.MaNv);
			if (nhanVien != null)
			{
				// Cập nhật trạng thái nhân viên thành false (nghỉ việc)
				nhanVien.TrangThai = false;
			}
			try
			{
				await _context.SaveChangesAsync();
			}
			catch (DbUpdateConcurrencyException)
			{
				if (!HopDongExists(id))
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
		// cập nhật trạng thái hợp đồng thành "hết hạn" và tạo 1 hợp đồng với các thông tin mới
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpPost("GiaHanHopDong/{id}")]
		public async Task<IActionResult> GiaHanHopDong(int id, HopDong newHopDong)
		{
			var oldHopDong = await _context.HopDongs.FindAsync(id);
			if (oldHopDong == null)
			{
				return NotFound();
			}
			oldHopDong.TrangThai = "Hết hạn";
			_context.HopDongs.Add(newHopDong);
			try
			{
				await _context.SaveChangesAsync();
			}
			catch (DbUpdateConcurrencyException)
			{
				if (!HopDongExists(id))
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


		private bool HopDongExists(int id)
        {
            return _context.HopDongs.Any(e => e.Id == id);
        }
    }
}
