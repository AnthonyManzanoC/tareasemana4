
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SolarOps.Web.Data;
using System.Linq;
using System.Threading.Tasks;

namespace SolarOps.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var openWOs = await _context.WorkOrders.Where(w => w.Status != "Closed").OrderByDescending(w => w.CreatedAt).Take(5).ToListAsync();
            var lastReads = await _context.SensorReadings.Include(r => r.Asset).OrderByDescending(r => r.ReadingTime).Take(10).ToListAsync();
            ViewBag.OpenWorkOrders = openWOs;
            ViewBag.LastReadings = lastReads;
            return View();
        }

        public IActionResult Privacy() => View();
    }
}
