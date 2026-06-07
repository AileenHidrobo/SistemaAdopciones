using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SistemaAdopciones.Data;
using SistemaAdopciones.Models;

namespace SistemaAdopciones.Controllers
{
    public class SeguimientoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SeguimientoController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Seguimiento
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Seguimientos.Include(s => s.Refugio);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Seguimiento/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var seguimiento = await _context.Seguimientos
                .Include(s => s.Refugio)
                .FirstOrDefaultAsync(m => m.SeguimientoId == id);
            if (seguimiento == null)
            {
                return NotFound();
            }

            return View(seguimiento);
        }

        // GET: Seguimiento/Create
        public IActionResult Create()
        {
            ViewData["RefugioId"] = new SelectList(_context.Refugios, "RefugioId", "RefugioId");
            return View();
        }

        // POST: Seguimiento/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SeguimientoId,FechaVisita,Observacion,EstadoMascota,RefugioId,Recomendacion")] Seguimiento seguimiento)
        {
            if (ModelState.IsValid)
            {
                _context.Add(seguimiento);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["RefugioId"] = new SelectList(_context.Refugios, "RefugioId", "RefugioId", seguimiento.RefugioId);
            return View(seguimiento);
        }

        // GET: Seguimiento/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var seguimiento = await _context.Seguimientos.FindAsync(id);
            if (seguimiento == null)
            {
                return NotFound();
            }
            ViewData["RefugioId"] = new SelectList(_context.Refugios, "RefugioId", "RefugioId", seguimiento.RefugioId);
            return View(seguimiento);
        }

        // POST: Seguimiento/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("SeguimientoId,FechaVisita,Observacion,EstadoMascota,RefugioId,Recomendacion")] Seguimiento seguimiento)
        {
            if (id != seguimiento.SeguimientoId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(seguimiento);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SeguimientoExists(seguimiento.SeguimientoId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["RefugioId"] = new SelectList(_context.Refugios, "RefugioId", "RefugioId", seguimiento.RefugioId);
            return View(seguimiento);
        }

        // GET: Seguimiento/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var seguimiento = await _context.Seguimientos
                .Include(s => s.Refugio)
                .FirstOrDefaultAsync(m => m.SeguimientoId == id);
            if (seguimiento == null)
            {
                return NotFound();
            }

            return View(seguimiento);
        }

        // POST: Seguimiento/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var seguimiento = await _context.Seguimientos.FindAsync(id);
            if (seguimiento != null)
            {
                _context.Seguimientos.Remove(seguimiento);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SeguimientoExists(int id)
        {
            return _context.Seguimientos.Any(e => e.SeguimientoId == id);
        }
    }
}
