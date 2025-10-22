using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySalesMvc.Web.Data;
using MySalesMvc.Web.ViewModels;

[Authorize]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _db;
    public DashboardController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var vm = new DashboardVm
        {
            TotalCustomers = await _db.Customers.CountAsync(),
            ActiveCustomers = await _db.Customers.CountAsync(c => c.IsActive),
            TotalItems = await _db.Items.CountAsync(),
            ActiveItems = await _db.Items.CountAsync(i => i.IsActive),
            // sample data for charts (replace with real stats)
            Last15DaysViews = Enumerable.Range(0, 15).Select(i => Random.Shared.Next(400, 4400)).ToArray()
        };
        return View(vm);
    }
}
