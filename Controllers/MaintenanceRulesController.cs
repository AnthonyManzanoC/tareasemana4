
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SolarOps.Web.Data;
using SolarOps.Web.Models;
using System.Threading.Tasks;
using System.Linq;

namespace SolarOps.Web.Controllers
{
    public class MaintenanceRulesController : Controller
    {
        private readonly AppDbContext _context;
        public MaintenanceRulesController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var q = _context.MaintenanceRules.Include(r => r.Asset);
            return View(await q.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var entity = await _context.MaintenanceRules.Include(r => r.Asset).FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null) return NotFound();
            return View(entity);
        }

        public IActionResult Create()
        {
            ViewData["AssetId"] = new SelectList(_context.Assets, "Id", "Name");
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MaintenanceRule rule)
        {
            if (ModelState.IsValid)
            {
                _context.Add(rule);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["AssetId"] = new SelectList(_context.Assets, "Id", "Name", rule.AssetId);
            return View(rule);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var entity = await _context.MaintenanceRules.FindAsync(id);
            if (entity == null) return NotFound();
            ViewData["AssetId"] = new SelectList(_context.Assets, "Id", "Name", entity.AssetId);
            return View(entity);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MaintenanceRule rule)
        {
            if (id != rule.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(rule);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.MaintenanceRules.Any(e => e.Id == id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["AssetId"] = new SelectList(_context.Assets, "Id", "Name", rule.AssetId);
            return View(rule);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var entity = await _context.MaintenanceRules.Include(r => r.Asset).FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null) return NotFound();
            return View(entity);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var entity = await _context.MaintenanceRules.FindAsync(id);
            if (entity != null)
            {
                _context.MaintenanceRules.Remove(entity);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
