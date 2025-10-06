using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class AsiakkaatController : Controller
    {

        private readonly AsiakasDbContext _context = new AsiakasDbContext();


        // GET: Asiakkaat
        public async Task<IActionResult> Index(string search)
        {
            if (!string.IsNullOrEmpty(search))
            {
                var hakutulos = _context.Asiakkaats.Where(s => s.Nimi.Contains(search));
                return View(await hakutulos.ToListAsync());
            }

            return View(await _context.Asiakkaats.ToListAsync());

        }

        // GET: Asiakkaat/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var asiakkaat = await _context.Asiakkaats
                .FirstOrDefaultAsync(m => m.AsiakasId == id);
            if (asiakkaat == null)
            {
                return NotFound();
            }

            return View(asiakkaat);
        }

        // GET: Asiakkaat/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Asiakkaat/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("AsiakasId,Nimi,Puhelin,Osoite,Sahkoposti")] Asiakkaat asiakkaat)
        {
            if (ModelState.IsValid)
            {
                _context.Add(asiakkaat);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(asiakkaat);
        }

        // GET: Asiakkaat/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var asiakkaat = await _context.Asiakkaats.FindAsync(id);
            if (asiakkaat == null)
            {
                return NotFound();
            }
            return View(asiakkaat);
        }

        // POST: Asiakkaat/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("AsiakasId,Nimi,Puhelin,Osoite,Sahkoposti")] Asiakkaat asiakkaat)
        {
            if (id != asiakkaat.AsiakasId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(asiakkaat);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AsiakkaatExists(asiakkaat.AsiakasId))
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
            return View(asiakkaat);
        }

        // GET: Asiakkaat/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var asiakkaat = await _context.Asiakkaats
                .FirstOrDefaultAsync(m => m.AsiakasId == id);
            if (asiakkaat == null)
            {
                return NotFound();
            }

            return View(asiakkaat);
        }

        // POST: Asiakkaat/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var asiakkaat = await _context.Asiakkaats.FindAsync(id);
            if (asiakkaat != null)
            {
                _context.Asiakkaats.Remove(asiakkaat);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AsiakkaatExists(int id)
        {
            return _context.Asiakkaats.Any(e => e.AsiakasId == id);
        }
    }
}
