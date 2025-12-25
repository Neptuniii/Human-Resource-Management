using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using QlyNhanSu.Models;

namespace QlyNhanSu.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LuongsController : ControllerBase
    {
        private readonly QlyNhanSuContext _context;

        public LuongsController(QlyNhanSuContext context)
        {
            _context = context;
        }

		// GET: api/Luongs
		[Authorize]
		[HttpGet]
        public async Task<ActionResult<IEnumerable<Luong>>> GetLuongs()
        {
            return await _context.Luongs.ToListAsync();
        }

		[Authorize]
		[HttpGet("{id}")]
		public async Task<IActionResult> GetLuong(int id)
		{
			var luong = await _context.Luongs
				.Include(l => l.MaNvNavigation) // lấy thông tin nhân viên
				.Where(l => l.Id == id)
				.Select(l => new
				{
					l.Id,
					l.MaNv,
					HoTen = l.MaNvNavigation.HoTen,
					MaNVCode = l.MaNvNavigation.MaNv,
					l.Thang,
					l.Nam,
					l.LuongCoBan,
					l.HSLuong,
					l.Thuong,
					l.Phat,
					l.UngLuong,
					l.TongLuong
				})
				.FirstOrDefaultAsync();

			if (luong == null)
			{
				return NotFound();
			}

			return Ok(luong);
		}


		// PUT: api/Luongs/5
		// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpPut("{id}")]
        public async Task<IActionResult> PutLuong(int id, Luong luong)
        {
            if (id != luong.Id)
            {
                return BadRequest();
            }

            _context.Entry(luong).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LuongExists(id))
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

		// POST: api/Luongs
		// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpPost]
        public async Task<ActionResult<Luong>> PostLuong(Luong luong)
        {
            _context.Luongs.Add(luong);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetLuong", new { id = luong.Id }, luong);
        }

		// DELETE: api/Luongs/5
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLuong(int id)
        {
            var luong = await _context.Luongs.FindAsync(id);
            if (luong == null)
            {
                return NotFound();
            }

            _context.Luongs.Remove(luong);
            await _context.SaveChangesAsync();

            return NoContent();
        }

		[Authorize]
		[HttpGet("Search")]
		public async Task<IActionResult> SearchLuongs(string query = "", int? month = null, int? year = null, int page = 1, int pageSize = 10)
		{
			query = query?.Trim().ToLower() ?? "";

			var luongQuery = _context.Luongs
				.Include(l => l.MaNvNavigation)
				.Where(l =>
					(string.IsNullOrEmpty(query) ||
					 l.MaNvNavigation.HoTen.ToLower().Contains(query) ||
					 l.MaNvNavigation.MaNv.ToLower().Contains(query))
					&&
					(!month.HasValue || l.Thang == month.Value)
					&&
					(!year.HasValue || l.Nam == year.Value)
				);

			var totalItems = await luongQuery.CountAsync();
			var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

			var data = await luongQuery
					.OrderByDescending(l => l.Nam)
					.ThenByDescending(l => l.Thang)
					.Skip((page - 1) * pageSize)
					.Take(pageSize)
					.Select(l => new
					{
						l.Id,
						l.MaNv,
						HoTen = l.MaNvNavigation.HoTen,
						MaNVCode = l.MaNvNavigation.MaNv,
						l.TongLuong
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


		private bool LuongExists(int id)
        {
            return _context.Luongs.Any(e => e.Id == id);
        }
    }
}
