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
    public class ChamCongsController : ControllerBase
    {
        private readonly QlyNhanSuContext _context;

        public ChamCongsController(QlyNhanSuContext context)
        {
            _context = context;
        }

		// GET: api/ChamCongs
		[Authorize]
		[HttpGet]
        public async Task<ActionResult<IEnumerable<ChamCong>>> GetChamCongs()
        {
            return await _context.ChamCongs.ToListAsync();
        }

        // GET: api/ChamCongs/5
        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<ChamCong>> GetChamCong(int id)
        {
            var chamCong = await _context.ChamCongs.FindAsync(id);

            if (chamCong == null)
            {
                return NotFound();
            }

            return chamCong;
        }

		// PUT: api/ChamCongs/5
		// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpPut("{id}")]
        public async Task<IActionResult> PutChamCong(int id, ChamCong chamCong)
        {
            if (id != chamCong.Id)
            {
                return BadRequest();
            }

            _context.Entry(chamCong).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ChamCongExists(id))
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

		// POST: api/ChamCongs
		// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpPost]
        public async Task<ActionResult<ChamCong>> PostChamCong(ChamCong chamCong)
        {
            _context.ChamCongs.Add(chamCong);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetChamCong", new { id = chamCong.Id }, chamCong);
        }

		// DELETE: api/ChamCongs/5
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpDelete("{id}")]
        public async Task<IActionResult> DeleteChamCong(int id)
        {
            var chamCong = await _context.ChamCongs.FindAsync(id);
            if (chamCong == null)
            {
                return NotFound();
            }

            _context.ChamCongs.Remove(chamCong);
            await _context.SaveChangesAsync();

            return NoContent();
        }

		[Authorize]
		[HttpGet("search")]
		public async Task<IActionResult> SearchChamCongs(string query = "", DateTime? date = null, int page = 1, int pageSize = 10)
		{
			if (page <= 0) page = 1;
			if (pageSize <= 0) pageSize = 10;

			query = query?.Trim().ToLower() ?? "";

			if (date == null)
			{
				date = DateTime.Now.Date;
			}

			var role = User.FindFirst(ClaimTypes.Role)?.Value;
			var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

			int? filterNV = null;

			if (int.TryParse(userId, out int nvId))
			{
				filterNV = nvId;
			}

			var chamCongQuery = _context.ChamCongs
				.Include(c => c.MaNvNavigation)
				.Where(c =>
					c.Ngay == DateOnly.FromDateTime(date.Value) &&
					(filterNV == null || c.MaNv == filterNV)   
					&&
					(
						string.IsNullOrEmpty(query) ||
						c.MaNvNavigation.HoTen.ToLower().Contains(query) ||
						c.MaNvNavigation.MaNv.ToLower().Contains(query)
					)
				)
				.Select(c => new
				{
					c.Id,
					c.MaNv,
					HoTen = c.MaNvNavigation.HoTen,
					MaNvCode = c.MaNvNavigation.MaNv,
					c.Ngay,
					c.GioVao,
					c.GioRa
				});

			var totalItems = await chamCongQuery.CountAsync();
			var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

			var data = await chamCongQuery
				.OrderBy(c => c.MaNv)
				.ThenBy(c => c.GioVao)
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


		private bool ChamCongExists(int id)
        {
            return _context.ChamCongs.Any(e => e.Id == id);
        }
    }
}
