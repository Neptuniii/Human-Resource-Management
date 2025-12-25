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
    public class PhongBansController : ControllerBase
    {
        private readonly QlyNhanSuContext _context;

        public PhongBansController(QlyNhanSuContext context)
        {
            _context = context;
        }

		//get
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpGet]
		public async Task<ActionResult<IEnumerable<PhongBan>>> GetPhongBans()
		{
			var phongBans = await _context.PhongBans.ToListAsync();
			return Ok(phongBans);
		}

		// GET: api/PhongBans/5
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpGet("{id}")]
        public async Task<ActionResult<PhongBan>> GetPhongBan(int id)
        {
            var phongBan = await _context.PhongBans.FindAsync(id);

            if (phongBan == null)
            {
                return NotFound();
            }

            return phongBan;
        }

		// PUT: api/PhongBans/5
		// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpPut("{id}")]
        public async Task<IActionResult> PutPhongBan(int id, PhongBan phongBan)
        {
            if (id != phongBan.Id)
            {
                return BadRequest();
            }

            _context.Entry(phongBan).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PhongBanExists(id))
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

		// POST: api/PhongBans
		// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpPost]
        public async Task<ActionResult<PhongBan>> PostPhongBan(PhongBan phongBan)
        {
            _context.PhongBans.Add(phongBan);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPhongBan", new { id = phongBan.Id }, phongBan);
        }

		[Authorize(Roles = "Admin,QuanLy")]
		[HttpGet("Search")]
		public async Task<IActionResult> SearchPhongBans(string query = "", int page = 1, int pageSize = 10)
		{
			if (page <= 0) page = 1;
			if (pageSize <= 0) pageSize = 10;

			query = query?.Trim().ToLower() ?? "";

			var phongBansQuery = _context.PhongBans
				.Where(t =>
					string.IsNullOrEmpty(query) ||
					t.TenPhongBan.ToLower().Contains(query)
				)
				.Select(t => new
				{
					t.Id,
					t.MaPhongBan,
					t.TenPhongBan,
					t.MoTa
				});

			var totalItems = await phongBansQuery.CountAsync();
			var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

			var data = await phongBansQuery
				.OrderBy(t => t.MaPhongBan)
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

		// DELETE: api/PhongBans/5
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpDelete("{id}")]
        public async Task<IActionResult> DeletePhongBan(int id)
        {
            var phongBan = await _context.PhongBans.FindAsync(id);
            if (phongBan == null)
            {
                return NotFound();
            }
			var hasNhanVien = await _context.NhanViens.AnyAsync(nv => nv.MaPhongBan == phongBan.Id);
			if (hasNhanVien)
			{
				return BadRequest("Không thể xóa phòng ban này vì có nhân viên đang hoạt động.");
			}

			_context.PhongBans.Remove(phongBan);
            await _context.SaveChangesAsync();

            return NoContent();
        }


        private bool PhongBanExists(int id)
        {
            return _context.PhongBans.Any(e => e.Id == id);
        }
    }
}
