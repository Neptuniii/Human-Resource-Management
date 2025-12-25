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
    public class BaoHiemsController : ControllerBase
    {
        private readonly QlyNhanSuContext _context;

        public BaoHiemsController(QlyNhanSuContext context)
        {
            _context = context;
        }

		// GET: api/BaoHiems
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpGet]
        public async Task<ActionResult<IEnumerable<BaoHiem>>> GetBaoHiems()
        {
            return await _context.BaoHiems.ToListAsync();
        }

		// GET: api/BaoHiems/5
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpGet("{id}")]
        public async Task<ActionResult<BaoHiem>> GetBaoHiem(int id)
        {
            var baoHiem = await _context.BaoHiems.FindAsync(id);

            if (baoHiem == null)
            {
                return NotFound();
            }

            return baoHiem;
        }

		// PUT: api/BaoHiems/5
		// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpPut("{id}")]
        public async Task<IActionResult> PutBaoHiem(int id, BaoHiem baoHiem)
        {
            if (id != baoHiem.Id)
            {
                return BadRequest();
            }

            _context.Entry(baoHiem).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BaoHiemExists(id))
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

		// POST: api/BaoHiems
		// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpPost]
        public async Task<ActionResult<BaoHiem>> PostBaoHiem(BaoHiem baoHiem)
        {
            _context.BaoHiems.Add(baoHiem);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetBaoHiem", new { id = baoHiem.Id }, baoHiem);
        }

		// DELETE: api/BaoHiems/5
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBaoHiem(int id)
        {
            var baoHiem = await _context.BaoHiems.FindAsync(id);
            if (baoHiem == null)
            {
                return NotFound();
            }

            _context.BaoHiems.Remove(baoHiem);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool BaoHiemExists(int id)
        {
            return _context.BaoHiems.Any(e => e.Id == id);
        }
    }
}
