
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SolarOps.Web.Data;
using SolarOps.Web.Models;
using System.Threading.Tasks;
using System.Linq;

namespace SolarOps.Web.Controllers
{
    public class WorkOrdersController : Controller
    {
        private readonly AppDbContext _context;
        public WorkOrdersController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var q = _context.WorkOrders.Include(w => w.Asset).Include(w => w.Technician);
            return View(await q.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var entity = await _context.WorkOrders.Include(w => w.Asset).Include(w => w.Technician).FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null) return NotFound();
            return View(entity);
        }

        public IActionResult Create()
        {
            ViewData["AssetId"] = new SelectList(_context.Assets, "Id", "Name");
            ViewData["TechnicianId"] = new SelectList(_context.Technicians, "Id", "FullName");
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WorkOrder wo)
        {
            if (ModelState.IsValid)
            {
                _context.Add(wo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["AssetId"] = new SelectList(_context.Assets, "Id", "Name", wo.AssetId);
            ViewData["TechnicianId"] = new SelectList(_context.Technicians, "Id", "FullName", wo.TechnicianId);
            return View(wo);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var entity = await _context.WorkOrders.FindAsync(id);
            if (entity == null) return NotFound();
            ViewData["AssetId"] = new SelectList(_context.Assets, "Id", "Name", entity.AssetId);
            ViewData["TechnicianId"] = new SelectList(_context.Technicians, "Id", "FullName", entity.TechnicianId);
            return View(entity);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, WorkOrder wo)
        {
            if (id != wo.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(wo);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.WorkOrders.Any(e => e.Id == id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["AssetId"] = new SelectList(_context.Assets, "Id", "Name", wo.AssetId);
            ViewData["TechnicianId"] = new SelectList(_context.Technicians, "Id", "FullName", wo.TechnicianId);
            return View(wo);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var entity = await _context.WorkOrders.Include(w => w.Asset).Include(w => w.Technician).FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null) return NotFound();
            return View(entity);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var entity = await _context.WorkOrders.FindAsync(id);
            if (entity != null)
            {
                _context.WorkOrders.Remove(entity);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
