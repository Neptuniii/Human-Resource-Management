using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QlyNhanSu.Models;
using QlyNhanSu.Services;

namespace QlyNhanSu.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
		private readonly DashboardService _dashboardService;

		public DashboardController(QlyNhanSuContext context)
		{
			_dashboardService = new DashboardService(context);
		}


		// Dashboard cho Admin
		[Authorize(Roles = "Admin,QuanLy")]
		[HttpGet("admin")]
		public async Task<IActionResult> GetAdminDashboard()
		{
			var result = await _dashboardService.GetAdminDashboardAsync();
			return Ok(result);
		}

		// Dashboard cho Nhân viên
		[Authorize]
		[HttpGet("employee/{userId}")]
		public async Task<IActionResult> GetEmployeeDashboard(int userId)
		{
			var result = await _dashboardService.GetEmployeeDashboardAsync(userId);
			return Ok(result);
		}
	}
}
