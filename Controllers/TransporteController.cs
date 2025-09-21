using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgenciaViagensApp.Data;
using AgenciaViagensApp.Models;

namespace AgenciaViagensApp.Controllers
{
    public class TransporteController : Controller
    {
        private readonly AgenciaViagensContext _context;

        public TransporteController(AgenciaViagensContext context)
        {
            _context = context;
        }

        // GET: Transporte
        public async Task<IActionResult> Index()
        {
            var transportes = await _context.Transportes
                .OrderBy(t => t.Nome)
                .ToListAsync();
            return View(transportes);
        }

        // GET: Transporte/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var transporte = await _context.Transportes
                .Include(t => t.Viagens)
                .ThenInclude(v => v.Cliente)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (transporte == null)
            {
                return NotFound();
            }

            return View(transporte);
        }

        // GET: Transporte/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Transporte/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nome,Tipo,Empresa,Modelo,Capacidade,Descricao,PrecoPorKm,Ativo")] Transporte transporte)
        {
            if (ModelState.IsValid)
            {
                // Validações de negócio
                if (transporte.PrecoPorKm <= 0)
                {
                    ModelState.AddModelError("PrecoPorKm", "O preço por quilômetro deve ser maior que zero.");
                }
                else if (transporte.Capacidade <= 0)
                {
                    ModelState.AddModelError("Capacidade", "A capacidade deve ser maior que zero.");
                }
                else
                {
                    transporte.DataCadastro = DateTime.Now;
                    _context.Add(transporte);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Transporte cadastrado com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
            }
            return View(transporte);
        }

        // GET: Transporte/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var transporte = await _context.Transportes.FindAsync(id);
            if (transporte == null)
            {
                return NotFound();
            }
            return View(transporte);
        }

        // POST: Transporte/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nome,Tipo,Empresa,Modelo,Capacidade,Descricao,PrecoPorKm,Ativo,DataCadastro")] Transporte transporte)
        {
            if (id != transporte.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                // Validações de negócio
                if (transporte.PrecoPorKm <= 0)
                {
                    ModelState.AddModelError("PrecoPorKm", "O preço por quilômetro deve ser maior que zero.");
                }
                else if (transporte.Capacidade <= 0)
                {
                    ModelState.AddModelError("Capacidade", "A capacidade deve ser maior que zero.");
                }
                else
                {
                    try
                    {
                        _context.Update(transporte);
                        await _context.SaveChangesAsync();
                        TempData["SuccessMessage"] = "Transporte atualizado com sucesso!";
                        return RedirectToAction(nameof(Index));
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!TransporteExists(transporte.Id))
                        {
                            return NotFound();
                        }
                        else
                        {
                            throw;
                        }
                    }
                }
            }
            return View(transporte);
        }

        // GET: Transporte/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var transporte = await _context.Transportes
                .Include(t => t.Viagens)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (transporte == null)
            {
                return NotFound();
            }

            return View(transporte);
        }

        // POST: Transporte/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var transporte = await _context.Transportes
                .Include(t => t.Viagens)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (transporte != null)
            {
                if (transporte.Viagens.Any())
                {
                    TempData["ErrorMessage"] = "Não é possível excluir este transporte pois ele possui viagens cadastradas.";
                    return RedirectToAction(nameof(Delete), new { id = id });
                }

                _context.Transportes.Remove(transporte);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Transporte excluído com sucesso!";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Transporte/ToggleStatus/5
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var transporte = await _context.Transportes.FindAsync(id);
            if (transporte == null)
            {
                return NotFound();
            }

            transporte.Ativo = !transporte.Ativo;
            _context.Update(transporte);
            await _context.SaveChangesAsync();

            var status = transporte.Ativo ? "ativado" : "desativado";
            TempData["SuccessMessage"] = $"Transporte {status} com sucesso!";

            return RedirectToAction(nameof(Index));
        }

        private bool TransporteExists(int id)
        {
            return _context.Transportes.Any(e => e.Id == id);
        }
    }
}

