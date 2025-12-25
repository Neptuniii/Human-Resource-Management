using Microsoft.EntityFrameworkCore;
using QlyNhanSu.Models;

public class CalculateSalaryService : BackgroundService
{
	public static decimal CalculateSalary(decimal luongCoBan, double heSoLuong, decimal tongThuong, decimal tongPhat, decimal ungLuong)
	{
		return luongCoBan * (decimal)heSoLuong + tongThuong - tongPhat - ungLuong;
	}

	private readonly IServiceScopeFactory _scopeFactory;

	public CalculateSalaryService(IServiceScopeFactory scopeFactory)
	{
		_scopeFactory = scopeFactory;
	}

	public async Task CalculateMonthlySalaryAsync()
	{
		using var scope = _scopeFactory.CreateScope();
		var context = scope.ServiceProvider.GetRequiredService<QlyNhanSuContext>();

		// Tính tháng trước
		DateTime now = DateTime.Now;
		int targetMonth = now.AddMonths(-1).Month;
		int targetYear = now.AddMonths(-1).Year;

		// ❗ Cách 2: nếu đã tồn tại => KHÔNG TÍNH LẠI
		bool daTinh = await context.Luongs
			.AnyAsync(x => x.Thang == targetMonth && x.Nam == targetYear);

		if (daTinh)
		{
			Console.WriteLine($"⚠️ Lương tháng {targetMonth}/{targetYear} đã tồn tại → BỎ QUA");
			return;
		}

		var employees = await context.NhanViens.ToListAsync();

		foreach (var nv in employees)
		{
			// Lấy hợp đồng mới nhất
			var hopdong = await context.HopDongs
				.Where(h => h.MaNv == nv.Id)
				.OrderByDescending(h => h.NgayKy)
				.FirstOrDefaultAsync();

			decimal luongCoBan = hopdong?.LuongCoBan ?? 0;

			// Lấy chức vụ
			var chucvu = await context.ChucVus
				.FirstOrDefaultAsync(c => c.Id == nv.MaChucVu);

			double heSoLuong = chucvu?.HeSoLuong ?? 1.0;

			// Lấy thưởng/phạt tháng
			var thuongPhatList = await context.ThuongPhats
				.Where(t => t.MaNv == nv.Id &&
							t.Ngay.HasValue &&
							t.Ngay.Value.Year == targetYear &&
							t.Ngay.Value.Month == targetMonth)
				.ToListAsync();

			decimal tongThuong = thuongPhatList
				.Where(t => t.Loai == "Thưởng")
				.Sum(t => t.SoTien ?? 0);

			decimal tongPhat = thuongPhatList
				.Where(t => t.Loai == "Phạt")
				.Sum(t => t.SoTien ?? 0);

			// Ứng lương tháng
			decimal ungLuong = await context.UngLuongs
				.Where(u => u.MaNv == nv.Id &&
							u.NgayUng.HasValue &&
							u.NgayUng.Value.Year == targetYear &&
							u.NgayUng.Value.Month == targetMonth)
				.SumAsync(u => (decimal?)u.SoTien) ?? 0;

			// Tính lương thực nhận
			decimal luongThucNhan = CalculateSalary(luongCoBan, heSoLuong, tongThuong, tongPhat, ungLuong);

			// Lưu bảng lương
			context.Luongs.Add(new Luong
			{
				MaNv = nv.Id,
				Thang = targetMonth,
				Nam = targetYear,
				LuongCoBan = luongCoBan,
				HSLuong = heSoLuong,
				Thuong = tongThuong,
				Phat = tongPhat,
				UngLuong = ungLuong,
				TongLuong = luongThucNhan
			});
		}

		await context.SaveChangesAsync();
		Console.WriteLine($"✅ Đã tính lương tháng {targetMonth}/{targetYear}");
	}

	protected override async Task ExecuteAsync(CancellationToken stoppingToken)
	{
		// Chạy 1 lần khi service khởi động
		await CalculateMonthlySalaryAsync();

		while (!stoppingToken.IsCancellationRequested)
		{
			var now = DateTime.Now;

			// Tự động chạy lúc 00:01 ngày mùng 1
			if (now.Day == 1 && now.Hour == 0 && now.Minute == 1)
			{
				await CalculateMonthlySalaryAsync();
			}

			await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
		}
	}
}
