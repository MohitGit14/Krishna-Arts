using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using krishna_arts.Data;
using krishna_arts.ViewModels;
using krishna_arts.Models;

namespace krishna_arts.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(DateTime? date)
        {
            var query = _context.Orders.AsQueryable();
            var filteredOrders = query;

            if (date.HasValue)
            {
                filteredOrders = query.Where(o => o.CreatedDate.Date == date.Value.Date);
            }

            // Calculate 7-day sales trend
            var salesTrend = new List<PerformanceChartPoint>();
            for (int i = 6; i >= 0; i--)
            {
                var targetDate = DateTime.Today.AddDays(-i);
                var dailyTotal = await query
                    .Where(o => o.CreatedDate.Date == targetDate.Date)
                    .SumAsync(o => (decimal?)o.TotalAmount) ?? 0;

                salesTrend.Add(new PerformanceChartPoint
                {
                    Label = targetDate.ToString("dd MMM"),
                    Value = dailyTotal
                });
            }

            var vm = new AdminDashboardViewModel
            {
                TotalProducts = await _context.Products.CountAsync(),
                TotalOrders = await _context.Orders.CountAsync(),
                TotalUsers = await _context.Users.CountAsync(),
                TotalRevenue = await _context.Orders.SumAsync(o => (decimal?)o.TotalAmount) ?? 0,
                
                SelectedDate = date,
                DailyRevenue = date.HasValue ? await filteredOrders.SumAsync(o => (decimal?)o.TotalAmount) ?? 0 : null,
                DailyOrders = date.HasValue ? await filteredOrders.CountAsync() : null,
                SalesTrend = salesTrend,

                RecentOrders = await filteredOrders
                    .Include(o => o.User)
                    .OrderByDescending(o => o.CreatedDate)
                    .ApplyFilteringLimit(date.HasValue)
                    .Select(o => new RecentOrderViewModel
                    {
                        OrderId = o.Id,
                        OrderCode = o.OrderCode ?? $"LEGACY-{o.Id}",
                        UserName = o.User != null ? o.User.FullName ?? o.User.Email : "Guest",
                        TotalAmount = o.TotalAmount,
                        Status = o.Status,
                        CreatedDate = o.CreatedDate
                    }).ToListAsync()
            };
            return View(vm);
        }
    }

    public static class OrderExtensions
    {
        public static IQueryable<Order> ApplyFilteringLimit(this IQueryable<Order> query, bool dateFiltered)
        {
            return dateFiltered ? query : query.Take(10);
        }
    }
}
