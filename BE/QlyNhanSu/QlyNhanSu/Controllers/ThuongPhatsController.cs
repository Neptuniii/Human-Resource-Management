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
    public class ThuongPhatsController : ControllerBase
    {
        private readonly QlyNhanSuContext _context;

        public ThuongPhatsController(QlyNhanSuContext context)
        {
            _context = context;
        }

		// GET: api/ThuongPhats
		[Authorize]
		[HttpGet]
        public async Task<ActionResult<IEnumerable<ThuongPhat>>> GetThuongPhats()
        {
            return await _context.ThuongPhats.ToListAsync();
        }

		// GET: api/ThuongPhats/5
		[Authorize]
		[HttpGet("{id}")]
        public async Task<ActionResult<ThuongPhat>> GetThuongPhat(int id)
        {
            var thuongPhat = await _context.ThuongPhats
                .Include(tp => tp.MaNvNavigation)
                .Where(tp => tp.Id == id)
                .Select(tp => new
                {
                    tp.Id,
					tp.MaNv,
					HoTen = tp.MaNvNavigation.HoTen,
					MaNVCode = tp.MaNvNavigation.MaNv,
					tp.SoTien,
					tp.LyDo,
					tp.Ngay,
					tp.Loai
				})
                .FirstOrDefaultAsync();

            if (thuongPhat == null)
            {
                return NotFound();
            }

            return Ok(thuongPhat);
		}

		// PUT: api/ThuongPhats/5
		// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpPut("{id}")]
        public async Task<IActionResult> PutThuongPhat(int id, ThuongPhat thuongPhat)
        {
            if (id != thuongPhat.Id)
            {
                return BadRequest();
            }

            _context.Entry(thuongPhat).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ThuongPhatExists(id))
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

		// POST: api/ThuongPhats
		// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpPost]
        public async Task<ActionResult<ThuongPhat>> PostThuongPhat(ThuongPhat thuongPhat)
        {
            _context.ThuongPhats.Add(thuongPhat);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetThuongPhat", new { id = thuongPhat.Id }, thuongPhat);
        }

		// DELETE: api/ThuongPhats/5
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpDelete("{id}")]
        public async Task<IActionResult> DeleteThuongPhat(int id)
        {
            var thuongPhat = await _context.ThuongPhats.FindAsync(id);
            if (thuongPhat == null)
            {
                return NotFound();
            }

            _context.ThuongPhats.Remove(thuongPhat);
            await _context.SaveChangesAsync();

            return NoContent();
        }

		[Authorize]
		[HttpGet("Search")]
		public async Task<IActionResult> SearchThuongPhats(string query = "", int? month = null, int? year = null, string type = "", int page = 1, int pageSize = 10)
		{
			query = query?.Trim().ToLower() ?? "";
			type = type?.Trim().ToLower() ?? "";

			var thuongPhatQuery = _context.ThuongPhats
				.Include(tp => tp.MaNvNavigation)
				.Where(tp =>
					(string.IsNullOrEmpty(query) ||
					 tp.MaNvNavigation.HoTen.ToLower().Contains(query) ||
					 tp.MaNvNavigation.MaNv.ToLower().Contains(query))
					&&
					(!month.HasValue || (tp.Ngay.HasValue && tp.Ngay.Value.Month == month.Value))
					&&
					(!year.HasValue || (tp.Ngay.HasValue && tp.Ngay.Value.Year == year.Value))
					&&
					(string.IsNullOrEmpty(type) || tp.Loai.ToLower() == type)
				);

			var totalItems = await thuongPhatQuery.CountAsync();
			var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

			var data = await thuongPhatQuery
				.OrderByDescending(tp => tp.Ngay)
				.Skip((page - 1) * pageSize)
				.Take(pageSize)
				.Select(tp => new {
					tp.Id,
					tp.MaNv,
					HoTen = tp.MaNvNavigation.HoTen,
                    MaNVCode = tp.MaNvNavigation.MaNv,
					tp.SoTien,
                    tp.LyDo,
					tp.Ngay,
					tp.Loai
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
		private bool ThuongPhatExists(int id)
        {
            return _context.ThuongPhats.Any(e => e.Id == id);
        }
    }
}
