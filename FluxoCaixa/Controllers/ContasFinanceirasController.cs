using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FluxoCaixa.Data;
using FluxoCaixa.Models;
using Microsoft.AspNetCore.Authorization;

namespace FluxoCaixa.Controllers
{
    [Authorize]
    public class ContasFinanceirasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContasFinanceirasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: ContasFinanceiras
        public async Task<IActionResult> Index(string searchString)
        {
            // Mantém o valor da busca na View
            ViewData["CurrentFilter"] = searchString;

            // Consulta base
            var contas = from c in _context.ContasFinanceiras
                         select c;

            // Se o usuário digitou algo, filtra
            if (!string.IsNullOrEmpty(searchString))
            {
                contas = contas.Where(c => c.Nome.Contains(searchString));
            }

            // Ordena alfabeticamente
            contas = contas.OrderBy(c => c.Nome);

            return View(await contas.AsNoTracking().ToListAsync());
        }

        // GET: ContasFinanceiras/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contaFinanceira = await _context.ContasFinanceiras
                .FirstOrDefaultAsync(m => m.ContaFinanceiraId == id);
            if (contaFinanceira == null)
            {
                return NotFound();
            }

            return View(contaFinanceira);
        }

        // GET: ContasFinanceiras/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ContasFinanceiras/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ContaFinanceiraId,Nome,Saldo")] ContaFinanceira contaFinanceira)
        {
            if (ModelState.IsValid)
            {
                _context.Add(contaFinanceira);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(contaFinanceira);
        }

        // GET: ContasFinanceiras/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contaFinanceira = await _context.ContasFinanceiras.FindAsync(id);
            if (contaFinanceira == null)
            {
                return NotFound();
            }
            return View(contaFinanceira);
        }

        // POST: ContasFinanceiras/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ContaFinanceiraId,Nome,Saldo")] ContaFinanceira contaFinanceira)
        {
            if (id != contaFinanceira.ContaFinanceiraId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(contaFinanceira);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ContaFinanceiraExists(contaFinanceira.ContaFinanceiraId))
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
            return View(contaFinanceira);
        }

        // GET: ContasFinanceiras/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contaFinanceira = await _context.ContasFinanceiras
                .FirstOrDefaultAsync(m => m.ContaFinanceiraId == id);
            if (contaFinanceira == null)
            {
                return NotFound();
            }

            return View(contaFinanceira);
        }

        // POST: ContasFinanceiras/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var contaFinanceira = await _context.ContasFinanceiras.FindAsync(id);
            if (contaFinanceira != null)
            {
                _context.ContasFinanceiras.Remove(contaFinanceira);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ContaFinanceiraExists(int id)
        {
            return _context.ContasFinanceiras.Any(e => e.ContaFinanceiraId == id);
        }
    }
}
