using FluxoCaixa.Data;
using FluxoCaixa.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace FluxoCaixa.Controllers
{
    [Authorize]
    public class FluxosController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly SignInManager<IdentityUser> _signInManager;

        public FluxosController(ApplicationDbContext context, SignInManager<IdentityUser> signInManager)
        {
            _context = context;
            _signInManager = signInManager;
        }

        // GET: Fluxos
        public async Task<IActionResult> Index(string searchString, int? contaFinanceiraId)
        {
            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentContaFinanceira"] = contaFinanceiraId;

            // Preencher o dropdown de Contas Financeiras
            ViewData["ContasFinanceiras"] = new SelectList(
                _context.ContasFinanceiras.OrderBy(c => c.Nome),
                "ContaFinanceiraId",
                "Nome"
            );

            // Consulta base com os includes
            var fluxos = _context.Fluxo
                .Include(f => f.Conta)
                .Include(f => f.ContaFinanceira)
                .Include(f => f.Usuario)
                .AsQueryable();

            // Filtro por nome da conta
            if (!string.IsNullOrEmpty(searchString))
            {
                fluxos = fluxos.Where(f => f.Conta.Nome.Contains(searchString));
            }

            // Filtro por conta financeira
            if (contaFinanceiraId.HasValue)
            {
                fluxos = fluxos.Where(f => f.ContaFinanceiraId == contaFinanceiraId.Value);
            }

            // Ordenar por data de movimentação (mais recente primeiro)
            fluxos = fluxos.OrderByDescending(f => f.DataMovimentacao);

            return View(await fluxos.AsNoTracking().ToListAsync());
        }

        // GET: Fluxos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fluxo = await _context.Fluxo
                .Include(f => f.Conta)
                .Include(f => f.ContaFinanceira)
                .Include(f => f.Usuario)
                .FirstOrDefaultAsync(m => m.FluxoId == id);
            if (fluxo == null)
            {
                return NotFound();
            }

            return View(fluxo);
        }

        // GET: Fluxos/Create
        public IActionResult Create()
        {
            ViewData["ContaId"] = new SelectList(_context.Conta, "ContaId", "Nome");
            ViewData["ContaFinanceiraId"] = new SelectList(_context.ContasFinanceiras, "ContaFinanceiraId", "Nome");
            ViewData["UsuarioId"] = new SelectList(_context.Users, "Id", "Email");
            return View();
        }

        // POST: Fluxos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FluxoId,DataMovimentacao,ContaFinanceiraId,ContaId,UsuarioId")] Fluxo fluxo)
        {
            if (ModelState.IsValid)
            {
                var contaFinanceira = _context.ContasFinanceiras.FirstOrDefault(p => p.ContaFinanceiraId == fluxo.ContaFinanceiraId);
                var conta = _context.Conta.Include(t => t.TipoConta).FirstOrDefault(p => p.ContaId == fluxo.ContaId);

                if (conta.TipoConta.Tipo == "R")
                {
                    contaFinanceira.Saldo += conta.Valor;
                }
                else if (conta.TipoConta.Tipo == "P")
                {
                    if (contaFinanceira.Saldo >= conta.Valor)
                    {
                        contaFinanceira.Saldo -= conta.Valor;
                    }
                    else
                    {
                        ViewData["Alerta"] = "Saldo insuficiente.";
                        ViewData["ContaId"] = new SelectList(_context.Conta, "ContaId", "Nome", fluxo.ContaId);
                        ViewData["ContaFinanceiraId"] = new SelectList(_context.ContasFinanceiras, "ContaFinanceiraId", "Nome", fluxo.ContaFinanceiraId);
                        ViewData["UsuarioId"] = new SelectList(_context.Users, "Id", "Email", fluxo.UsuarioId);
                        return View(fluxo);
                    }
                }

                fluxo.UsuarioId = _signInManager.UserManager.GetUserId(User);
                fluxo.DataMovimentacao = DateTime.Now;
                conta.Pago = true;

                _context.Add(fluxo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["ContaId"] = new SelectList(_context.Conta, "ContaId", "Nome", fluxo.ContaId);
            ViewData["ContaFinanceiraId"] = new SelectList(_context.ContasFinanceiras, "ContaFinanceiraId", "Nome", fluxo.ContaFinanceiraId);
            ViewData["UsuarioId"] = new SelectList(_context.Users, "Id", "Email", fluxo.UsuarioId);
            return View(fluxo);
        }

        // GET: Fluxos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fluxo = await _context.Fluxo.FindAsync(id);
            if (fluxo == null)
            {
                return NotFound();
            }

            ViewData["ContaId"] = new SelectList(_context.Conta, "ContaId", "Nome", fluxo.ContaId);
            ViewData["ContaFinanceiraId"] = new SelectList(_context.ContasFinanceiras, "ContaFinanceiraId", "Nome", fluxo.ContaFinanceiraId);
            ViewData["UsuarioId"] = new SelectList(_context.Users, "Id", "Email", fluxo.UsuarioId);
            return View(fluxo);
        }

        // POST: Fluxos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("FluxoId,DataMovimentacao,ContaFinanceiraId,ContaId,UsuarioId")] Fluxo fluxo)
        {
            if (id != fluxo.FluxoId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(fluxo);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FluxoExists(fluxo.FluxoId))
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

            ViewData["ContaId"] = new SelectList(_context.Conta, "ContaId", "Nome", fluxo.ContaId);
            ViewData["ContaFinanceiraId"] = new SelectList(_context.ContasFinanceiras, "ContaFinanceiraId", "Nome", fluxo.ContaFinanceiraId);
            ViewData["UsuarioId"] = new SelectList(_context.Users, "Id", "Email", fluxo.UsuarioId);
            return View(fluxo);
        }

        // GET: Fluxos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fluxo = await _context.Fluxo
                .Include(f => f.Conta)
                .Include(f => f.ContaFinanceira)
                .Include(f => f.Usuario)
                .FirstOrDefaultAsync(m => m.FluxoId == id);
            if (fluxo == null)
            {
                return NotFound();
            }

            return View(fluxo);
        }

        // POST: Fluxos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var fluxo = await _context.Fluxo.FindAsync(id);
            if (fluxo != null)
            {
                _context.Fluxo.Remove(fluxo);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FluxoExists(int id)
        {
            return _context.Fluxo.Any(e => e.FluxoId == id);
        }
    }
}
