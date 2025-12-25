
	using Microsoft.EntityFrameworkCore;
	using QlyNhanSu.Models;

	public class AnnualLeaveCreationService : BackgroundService
	{
		private readonly IServiceProvider _serviceProvider;

		public AnnualLeaveCreationService(IServiceProvider serviceProvider)
		{
			_serviceProvider = serviceProvider;
		}

		protected override async Task ExecuteAsync(CancellationToken stoppingToken)
		{
			while (!stoppingToken.IsCancellationRequested)
			{
				try
				{
					await RunScheduledTask(stoppingToken);
				}
				catch
				{
					// Log the error if needed
				}

				// Run once every 24 hours
				await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
			}
		}

		private async Task RunScheduledTask(CancellationToken stoppingToken)
		{
			var now = DateTime.Now;

			// Only trigger on January 1st
			if (now.Month == 1 && now.Day == 1)
			{
				int currentYear = now.Year;

				using var scope = _serviceProvider.CreateScope();
				var context = scope.ServiceProvider.GetRequiredService<QlyNhanSuContext>();

				// Get all active employees
				var activeEmployees = await context.NhanViens
					.Where(e => e.TrangThai == true)
					.ToListAsync(stoppingToken);

				foreach (var employee in activeEmployees)
				{
					// Prevent duplicate annual leave creation
					bool alreadyExists = await context.NghiPheps.AnyAsync(
						x => x.IdNv == employee.Id && x.Nam == currentYear,
						stoppingToken
					);

					if (!alreadyExists)
					{
						context.NghiPheps.Add(new NghiPhep
						{
							IdNv = employee.Id,
							Nam = currentYear,
							SoNgayNghi = 30,   
						});
					}
				}

				await context.SaveChangesAsync(stoppingToken);

				Console.WriteLine($"[AnnualLeaveService] Annual leave created for year {currentYear}");
			}
		}
	}
