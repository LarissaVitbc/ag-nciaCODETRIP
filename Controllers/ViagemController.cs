using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AgenciaViagensApp.Data;
using AgenciaViagensApp.Models;

namespace AgenciaViagensApp.Controllers
{
    public class ViagemController : Controller
    {
        private readonly AgenciaViagensContext _context;

        public ViagemController(AgenciaViagensContext context)
        {
            _context = context;
        }

        // GET: Viagem
        public async Task<IActionResult> Index()
        {
            var viagens = await _context.Viagens
                .Include(v => v.Cliente)
                .Include(v => v.Transporte)
                .OrderByDescending(v => v.DataPartida)
                .ToListAsync();
            return View(viagens);
        }

        // GET: Viagem/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var viagem = await _context.Viagens
                .Include(v => v.Cliente)
                .Include(v => v.Transporte)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (viagem == null)
            {
                return NotFound();
            }

            return View(viagem);
        }

        // GET: Viagem/Create
        public IActionResult Create()
        {
            ViewData["ClienteId"] = new SelectList(_context.Clientes.OrderBy(c => c.Nome), "Id", "Nome");
            ViewData["TransporteId"] = new SelectList(_context.Transportes.Where(t => t.Ativo).OrderBy(t => t.Nome), "Id", "Nome");
            return View();
        }

        // POST: Viagem/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Destino,Origem,DataPartida,DataRetorno,NumeroPassageiros,PrecoTotal,Observacoes,Status,ClienteId,TransporteId")] Viagem viagem)
        {
            if (ModelState.IsValid)
            {
                // Validações de negócio
                if (viagem.DataRetorno <= viagem.DataPartida)
                {
                    ModelState.AddModelError("DataRetorno", "A data de retorno deve ser posterior à data de partida.");
                }
                else if (viagem.DataPartida < DateTime.Now.Date)
                {
                    ModelState.AddModelError("DataPartida", "A data de partida não pode ser anterior à data atual.");
                }
                else
                {
                    viagem.DataCadastro = DateTime.Now;
                    _context.Add(viagem);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Viagem cadastrada com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
            }

            ViewData["ClienteId"] = new SelectList(_context.Clientes.OrderBy(c => c.Nome), "Id", "Nome", viagem.ClienteId);
            ViewData["TransporteId"] = new SelectList(_context.Transportes.Where(t => t.Ativo).OrderBy(t => t.Nome), "Id", "Nome", viagem.TransporteId);
            return View(viagem);
        }

        // GET: Viagem/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var viagem = await _context.Viagens.FindAsync(id);
            if (viagem == null)
            {
                return NotFound();
            }

            ViewData["ClienteId"] = new SelectList(_context.Clientes.OrderBy(c => c.Nome), "Id", "Nome", viagem.ClienteId);
            ViewData["TransporteId"] = new SelectList(_context.Transportes.Where(t => t.Ativo).OrderBy(t => t.Nome), "Id", "Nome", viagem.TransporteId);
            return View(viagem);
        }

        // POST: Viagem/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Destino,Origem,DataPartida,DataRetorno,NumeroPassageiros,PrecoTotal,Observacoes,Status,ClienteId,TransporteId,DataCadastro")] Viagem viagem)
        {
            if (id != viagem.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                // Validações de negócio
                if (viagem.DataRetorno <= viagem.DataPartida)
                {
                    ModelState.AddModelError("DataRetorno", "A data de retorno deve ser posterior à data de partida.");
                }
                else
                {
                    try
                    {
                        _context.Update(viagem);
                        await _context.SaveChangesAsync();
                        TempData["SuccessMessage"] = "Viagem atualizada com sucesso!";
                        return RedirectToAction(nameof(Index));
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!ViagemExists(viagem.Id))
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

            ViewData["ClienteId"] = new SelectList(_context.Clientes.OrderBy(c => c.Nome), "Id", "Nome", viagem.ClienteId);
            ViewData["TransporteId"] = new SelectList(_context.Transportes.Where(t => t.Ativo).OrderBy(t => t.Nome), "Id", "Nome", viagem.TransporteId);
            return View(viagem);
        }

        // GET: Viagem/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var viagem = await _context.Viagens
                .Include(v => v.Cliente)
                .Include(v => v.Transporte)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (viagem == null)
            {
                return NotFound();
            }

            return View(viagem);
        }

        // POST: Viagem/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var viagem = await _context.Viagens.FindAsync(id);
            if (viagem != null)
            {
                _context.Viagens.Remove(viagem);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Viagem excluída com sucesso!";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Viagem/CalcularPreco
        [HttpGet]
        public async Task<IActionResult> CalcularPreco(int transporteId, string origem, string destino)
        {
            if (transporteId == 0 || string.IsNullOrEmpty(origem) || string.IsNullOrEmpty(destino))
            {
                return Json(new { success = false, message = "Parâmetros inválidos" });
            }

            var transporte = await _context.Transportes.FindAsync(transporteId);
            if (transporte == null)
            {
                return Json(new { success = false, message = "Transporte não encontrado" });
            }

            // Simulação de cálculo de distância (em um sistema real, seria integrado com API de mapas)
            var distanciaKm = CalcularDistanciaSimulada(origem, destino);
            var precoCalculado = distanciaKm * transporte.PrecoPorKm;

            return Json(new { 
                success = true, 
                preco = precoCalculado.ToString("F2"),
                distancia = distanciaKm,
                precoPorKm = transporte.PrecoPorKm.ToString("F2")
            });
        }

        private decimal CalcularDistanciaSimulada(string origem, string destino)
        {
            // Simulação simples de cálculo de distância
            // Em um sistema real, seria integrado com Google Maps API ou similar
            var random = new Random();
            return random.Next(50, 1000); // Distância aleatória entre 50 e 1000 km
        }

        private bool ViagemExists(int id)
        {
            return _context.Viagens.Any(e => e.Id == id);
        }
    }
}

