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
    public class ContasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Contas
        public async Task<IActionResult> Index(string searchString)
        {
            // Mantém o texto de busca no campo
            ViewData["CurrentFilter"] = searchString;

            // Consulta base incluindo o TipoConta
            var contas = _context.Conta
                .Include(c => c.TipoConta)
                .AsQueryable();

            // Filtro de busca (por Nome, Valor e TipoConta)
            if (!string.IsNullOrEmpty(searchString))
            {
                contas = contas.Where(c =>
                    c.Nome.Contains(searchString) ||
                    c.Valor.ToString().Contains(searchString) ||
                    c.TipoConta.Nome.Contains(searchString));
            }

            // Ordenação:
            // 1º - Contas com Pago = false
            // 2º - Depois, por DataVencimento (ordem crescente)
            contas = contas
                .OrderBy(c => c.Pago)
                .ThenBy(c => c.DataVencimento);

            return View(await contas.AsNoTracking().ToListAsync());
        }

        // GET: Contas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var conta = await _context.Conta
                .Include(c => c.TipoConta)
                .FirstOrDefaultAsync(m => m.ContaId == id);
            if (conta == null)
            {
                return NotFound();
            }

            return View(conta);
        }

        // GET: Contas/Create
        public IActionResult Create()
        {
            ViewData["TipoContaId"] = new SelectList(_context.TipoConta, "TipoContaId", "Nome");
            return View();
        }

        // POST: Contas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ContaId,Nome,Valor,DataVencimento,Pago,TipoContaId")] Conta conta)
        {
            if (ModelState.IsValid)
            {
                _context.Add(conta);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["TipoContaId"] = new SelectList(_context.TipoConta, "TipoContaId", "Nome", conta.TipoContaId);
            return View(conta);
        }

        // GET: Contas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var conta = await _context.Conta.FindAsync(id);
            if (conta == null)
            {
                return NotFound();
            }
            ViewData["TipoContaId"] = new SelectList(_context.TipoConta, "TipoContaId", "Nome", conta.TipoContaId);
            return View(conta);
        }

        // POST: Contas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ContaId,Nome,Valor,DataVencimento,Pago,TipoContaId")] Conta conta)
        {
            if (id != conta.ContaId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(conta);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ContaExists(conta.ContaId))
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
            ViewData["TipoContaId"] = new SelectList(_context.TipoConta, "TipoContaId", "Nome", conta.TipoContaId);
            return View(conta);
        }

        // GET: Contas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var conta = await _context.Conta
                .Include(c => c.TipoConta)
                .FirstOrDefaultAsync(m => m.ContaId == id);
            if (conta == null)
            {
                return NotFound();
            }

            return View(conta);
        }

        // POST: Contas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var conta = await _context.Conta.FindAsync(id);
            if (conta != null)
            {
                _context.Conta.Remove(conta);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ContaExists(int id)
        {
            return _context.Conta.Any(e => e.ContaId == id);
        }
    }
}
