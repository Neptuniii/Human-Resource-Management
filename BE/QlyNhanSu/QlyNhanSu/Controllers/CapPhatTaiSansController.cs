using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QlyNhanSu.DTOs;
using QlyNhanSu.Models;

namespace QlyNhanSu.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CapPhatTaiSansController : ControllerBase
    {
        private readonly QlyNhanSuContext _context;

        public CapPhatTaiSansController(QlyNhanSuContext context)
        {
            _context = context;
        }

		// GET: api/CapPhatTaiSans
		[Authorize]
		[HttpGet]
        public async Task<ActionResult<IEnumerable<CapPhatTaiSan>>> GetCapPhatTaiSans()
        {
            return await _context.CapPhatTaiSans.ToListAsync();
        }

		// GET: api/CapPhatTaiSans/5
		// get chi tiết cấp phát tài sản và tên tài sản, tên người nhận theo id
		[Authorize]
		[HttpGet("{id}")]
		public async Task<ActionResult<object>> GetCapPhatTaiSan(int id)
		{
			var capPhatTaiSan = await _context.CapPhatTaiSans
				.Include(cpt => cpt.MaNvNavigation)
				.Include(cpt => cpt.MaTsNavigation)
				.Where(cpt => cpt.Id == id)
				.Select(cpt => new
				{
					cpt.Id,
					cpt.NgayCap,
					cpt.NgayTra,
					cpt.LyDoCapPhat,
					cpt.LyDoThuHoi,
					cpt.TrangThai,
					MaTs = cpt.MaTsNavigation.MaTs,
					TenTs = cpt.MaTsNavigation.TenTs,
					Loai = cpt.MaTsNavigation.Loai,
					HoTen = cpt.MaNvNavigation.HoTen
				})
				.FirstOrDefaultAsync();
			if (capPhatTaiSan == null)
			{
				return NotFound();
			}
			return capPhatTaiSan;
		}

		// PUT: api/CapPhatTaiSans/5
		// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
		// cập nhật theo ReturnAssetDTO và cập nhật trạng thái tài sản
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpPut("{id}")]
		public async Task<IActionResult> PutCapPhatTaiSan(int id, ReturnAssetDTO returnAssetDto)
		{
			using var Transaction = await _context.Database.BeginTransactionAsync();
			try
			{
				var capPhatTaiSan = await _context.CapPhatTaiSans.FindAsync(id);
				if (capPhatTaiSan == null)
				{
					return NotFound();
				}
				capPhatTaiSan.NgayTra = returnAssetDto.NgayTra;
				capPhatTaiSan.LyDoThuHoi = returnAssetDto.LyDoThuHoi;
				capPhatTaiSan.TrangThai = returnAssetDto.TrangThai;
				_context.CapPhatTaiSans.Update(capPhatTaiSan);
				await _context.SaveChangesAsync();
				//cập nhật trạng thái tài sản
				var taiSan = await _context.TaiSans.FindAsync(capPhatTaiSan.MaTs);
				if (taiSan == null)
				{
					throw new Exception("Tài sản không tồn tại.");
				}
				taiSan.TrangThai = "Trong kho";
				_context.TaiSans.Update(taiSan);
				await _context.SaveChangesAsync();
				await Transaction.CommitAsync();
			}
			catch (Exception ex)
			{
				await Transaction.RollbackAsync();
				return StatusCode(500, "Đã xảy ra lỗi khi cập nhật tài khoản: " + ex.Message);
			}
			return NoContent();
		}

		// POST: api/CapPhatTaiSans
		// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpPost]
		public async Task<ActionResult<CapPhatTaiSan>> PostCapPhatTaiSan(AllocateAssetDTO capphat)
		{
			using var Transaction = await _context.Database.BeginTransactionAsync();
			try
			{
				//tạo nhân viên mới
				var newCapPhat = new CapPhatTaiSan
				{
					MaNv = capphat.MaNv,
					MaTs = capphat.MaTs,
					NgayCap = capphat.NgayCap,
					LyDoCapPhat = capphat.LyDoBangiao,
					TrangThai = capphat.TrangThai,
				};
				_context.CapPhatTaiSans.Add(newCapPhat);
				await _context.SaveChangesAsync();
				//cập nhật trạng thái tài sản
				var taiSan = await _context.TaiSans.FindAsync(capphat.MaTs);
				if (taiSan == null)
				{
					throw new Exception("Tài sản không tồn tại.");
				}
				taiSan.TrangThai = "Đang sử dụng";
				_context.TaiSans.Update(taiSan);
				await _context.SaveChangesAsync();

				await Transaction.CommitAsync();
			}
			catch (Exception ex)
			{
				await Transaction.RollbackAsync();
				return StatusCode(500, "Đã xảy ra lỗi khi tạo tài khoản: " + ex.Message);
			}

			return Ok();
		}



		// DELETE: api/CapPhatTaiSans/5
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCapPhatTaiSan(int id)
        {
            var capPhatTaiSan = await _context.CapPhatTaiSans.FindAsync(id);
            if (capPhatTaiSan == null)
            {
                return NotFound();
            }

            _context.CapPhatTaiSans.Remove(capPhatTaiSan);
            await _context.SaveChangesAsync();

            return NoContent();
        }

		[Authorize]
		[HttpGet("Search")]
		public async Task<IActionResult> SearchCapPhatTaiSans(string query = "",string loai = "", string ttCP ="", int page = 1, int pageSize = 10)
		{
			if (page <= 0) page = 1;
			if (pageSize <= 0) pageSize = 10;

			query = query?.Trim().ToLower() ?? "";
			loai = loai?.Trim().ToLower() ?? "";
			ttCP = ttCP?.Trim().ToLower() ?? "";

			var capPhatTSQuery = _context.CapPhatTaiSans
                .Include(cpt => cpt.MaNvNavigation)
                .Include(cpt => cpt.MaTsNavigation)
				.Where(cpt =>
					(string.IsNullOrEmpty(query) ||
                    cpt.MaNvNavigation.HoTen.ToLower().Contains(query) ||
					cpt.MaTsNavigation.TenTs.ToLower().Contains(query)) &&
					(string.IsNullOrEmpty(loai) ||
					cpt.MaTsNavigation.Loai.ToLower().Contains(loai)) &&
					(string.IsNullOrEmpty(ttCP) ||
					cpt.TrangThai.ToLower().Contains(ttCP))
				)
				.Select(cpt => new
				{
                    cpt.Id,
                    cpt.NgayCap,
					cpt.TrangThai,
					MaTs = cpt.MaTsNavigation.MaTs,
					TenTs = cpt.MaTsNavigation.TenTs,
                    Loai = cpt.MaTsNavigation.Loai,
					HoTen = cpt.MaNvNavigation.HoTen
				});

			var totalItems = await capPhatTSQuery.CountAsync();
			var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

			var data = await capPhatTSQuery
				.OrderBy(cpt => cpt.Id)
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

		private bool CapPhatTaiSanExists(int id)
        {
            return _context.CapPhatTaiSans.Any(e => e.Id == id);
        }
    }
}
