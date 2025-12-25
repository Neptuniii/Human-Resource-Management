using Microsoft.EntityFrameworkCore;
using QlyNhanSu.Models;
using System;

namespace QlyNhanSu.Services
{
	public class DashboardService
	{
		private readonly QlyNhanSuContext _context;

		public DashboardService(QlyNhanSuContext context)
		{
			_context = context;
		}

		// Dashboard dành cho Admin
		public async Task<object> GetAdminDashboardAsync()
		{
			var today = DateTime.Today;
			var next30 = today.AddDays(30);
			var todayDateOnly = DateOnly.FromDateTime(DateTime.Today);
			var next30DateOnly = DateOnly.FromDateTime(DateTime.Today.AddDays(30));

			var totalEmployees = await _context.NhanViens.CountAsync();

			var attendanceToday = await _context.ChamCongs
				.CountAsync(x => x.Ngay == DateOnly.FromDateTime(today));

			var pendingRequests = await _context.Dons
				.CountAsync(x => x.TrangThai == "Chờ duyệt");

			var contractExpiring = await _context.HopDongs
				.CountAsync(x =>
					x.NgayKetThuc.HasValue &&
					x.NgayKetThuc.Value >= todayDateOnly &&
					x.NgayKetThuc.Value <= next30DateOnly &&
					x.TrangThai == "Hiệu lực"
				);

			return new
			{
				TotalEmployees = totalEmployees,
				AttendanceToday = attendanceToday,
				PendingRequests = pendingRequests,
				ContractsExpiringSoon = contractExpiring
			};
		}

		// Dashboard dành cho Nhân viên
		public async Task<object> GetEmployeeDashboardAsync(int userId)
		{
			var today = DateTime.Today;
			var firstDayOfMonth = new DateTime(today.Year, today.Month, 1);
			int currentYear = DateTime.Now.Year;

			// Ngày nghỉ còn lại
			var leaveRemaining = await _context.NghiPheps
				.Where(x => x.IdNv == userId && x.Nam == currentYear)
				.SumAsync(x => x.SoNgayNghi ?? 0);

			// Tổng đã nghỉ
			var totalAssetsUsing = await _context.CapPhatTaiSans
				.Where(x => x.MaNv == userId && x.NgayTra == null)
				.CountAsync();

			// Tổng thưởng trong tháng
			var rewardCount = await _context.ThuongPhats
				.Where(x => x.MaNv == userId
					&& x.Loai != null
					&& x.Loai.Trim().ToLower() == "thưởng"
					&& x.Ngay.HasValue
					&& x.Ngay.Value.Month == today.Month
					&& x.Ngay.Value.Year == today.Year)
				.CountAsync();

			// Tổng phạt trong tháng
			var penaltyCount = await _context.ThuongPhats
				.Where(x => x.MaNv == userId
					&& x.Loai != null
					&& x.Loai.Trim().ToLower() == "phạt"
					&& x.Ngay.HasValue
					&& x.Ngay.Value.Month == today.Month
					&& x.Ngay.Value.Year == today.Year)
				.CountAsync();


			return new
			{
				LeaveRemaining = leaveRemaining,
				TotalAssetsUsing = totalAssetsUsing,
				RewardCountThisMonth = rewardCount,
				PenaltyCountThisMonth = penaltyCount
			};
		}
	}
}
