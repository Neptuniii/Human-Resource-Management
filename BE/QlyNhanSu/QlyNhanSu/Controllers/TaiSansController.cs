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
    public class TaiSansController : ControllerBase
    {
        private readonly QlyNhanSuContext _context;

        public TaiSansController(QlyNhanSuContext context)
        {
            _context = context;
        }

		// GET: api/TaiSans
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpGet]
        public async Task<ActionResult<IEnumerable<TaiSan>>> GetTaiSans()
        {
            return await _context.TaiSans.ToListAsync();
        }

		// GET: api/TaiSans/5
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpGet("{id}")]
        public async Task<ActionResult<TaiSan>> GetTaiSan(int id)
        {
            var taiSan = await _context.TaiSans.FindAsync(id);

            if (taiSan == null)
            {
                return NotFound();
            }

            return taiSan;
        }

		// PUT: api/TaiSans/5
		// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpPut("{id}")]
        public async Task<IActionResult> PutTaiSan(int id, TaiSan taiSan)
        {
            if (id != taiSan.Id)
            {
                return BadRequest();
            }

            _context.Entry(taiSan).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TaiSanExists(id))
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

		// POST: api/TaiSans
		// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpPost]
        public async Task<ActionResult<TaiSan>> PostTaiSan(TaiSan taiSan)
        {
            _context.TaiSans.Add(taiSan);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetTaiSan", new { id = taiSan.Id }, taiSan);
        }

		// DELETE: api/TaiSans/5

		[Authorize(Roles = "Admin,QuanLy")]
		[HttpGet("Search")]
		public async Task<IActionResult> SearchTaiSans(string query = "",string loai ="", int page = 1, int pageSize = 10)
		{
			if (page <= 0) page = 1;
			if (pageSize <= 0) pageSize = 10;

			query = query?.Trim().ToLower() ?? "";
            loai = loai?.Trim().ToLower() ?? "";

			var taiSanQuery = _context.TaiSans
				.Where(ts => ts.TrangThai != "Đang sử dụng") // chỉ lấy tài sản rảnh
				.Where(ts =>
					(string.IsNullOrEmpty(query) ||
					ts.MaTs.ToLower().Contains(query) ||
					ts.TenTs.ToLower().Contains(query))
					&& (string.IsNullOrEmpty(loai) || ts.Loai.ToLower().Contains(loai))
				)
				.Select(ts => new
				{
					ts.Id,
					ts.MaTs,
					ts.TenTs,
					ts.Loai,
					ts.MoTa,
					ts.TrangThai
				});

			var totalItems = await taiSanQuery.CountAsync();
			var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

			var data = await taiSanQuery
				.OrderBy(ts => ts.MaTs)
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


		private bool TaiSanExists(int id)
        {
            return _context.TaiSans.Any(e => e.Id == id);
        }
    }
}
