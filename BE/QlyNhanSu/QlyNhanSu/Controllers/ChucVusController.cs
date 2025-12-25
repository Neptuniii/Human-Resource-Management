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
    public class ChucVusController : ControllerBase
    {
        private readonly QlyNhanSuContext _context;

        public ChucVusController(QlyNhanSuContext context)
        {
            _context = context;
        }

		//get
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpGet]
		public async Task<IActionResult> GetChucVus()
		{
			var chucVus = await _context.ChucVus.ToListAsync();
			return Ok(chucVus);
		}

		// GET: api/ChucVus/5
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpGet("{id}")]
		public async Task<IActionResult> GetChucVu(int id)
		{
			var chucVu = await _context.ChucVus.FindAsync(id);

			if (chucVu == null)
			{
				return NotFound();
			}

			return Ok(chucVu);
		}


		// PUT: api/ChucVus/5
		// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpPut("{id}")]
        public async Task<IActionResult> PutChucVu(int id, ChucVu chucVu)
        {
            if (id != chucVu.Id)
            {
                return BadRequest();
            }

            _context.Entry(chucVu).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ChucVuExists(id))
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

		// POST: api/ChucVus
		// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpPost]
        public async Task<ActionResult<ChucVu>> PostChucVu(ChucVu chucVu)
        {
            _context.ChucVus.Add(chucVu);
            await _context.SaveChangesAsync();

            return Ok(chucVu);
        }


		[Authorize(Roles = "Admin,QuanLy")]
		[HttpGet("Search")]
		public async Task<IActionResult> SearchChucVus(string query = "", int page = 1, int pageSize = 10)
		{
			if (page <= 0) page = 1;
			if (pageSize <= 0) pageSize = 10;

			query = query?.Trim().ToLower() ?? "";

			var chucVusQuery = _context.ChucVus
				.Where(t =>
					string.IsNullOrEmpty(query) ||
					t.TenCv.ToLower().Contains(query)
				)
				.Select(t => new
				{
					t.Id,
					t.MaCv,
					t.TenCv,
					t.HeSoLuong
				});

			var totalItems = await chucVusQuery.CountAsync();
			var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

			var data = await chucVusQuery
				.OrderBy(t => t.MaCv)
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

		//xóa chức vụ sẽ kiểm tra có nhân viên nào đang sử dụng chức vụ này không, nếu có thì không cho xóa
		// DELETE: api/ChucVus/5
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteChucVu(int id)
		{
			var chucVu = await _context.ChucVus.FindAsync(id);
			if (chucVu == null)
			{
				return NotFound();
			}
			var hasNhanVien = await _context.NhanViens.AnyAsync(nv => nv.MaChucVu == chucVu.Id);
			if (hasNhanVien)
			{
				return BadRequest("Không thể xóa chức vụ này vì có nhân viên đang sử dụng.");
			}
			_context.ChucVus.Remove(chucVu);
			await _context.SaveChangesAsync();
			return NoContent();
		}


		private bool ChucVuExists(int id)
        {
            return _context.ChucVus.Any(e => e.Id == id);
        }
    }
}
