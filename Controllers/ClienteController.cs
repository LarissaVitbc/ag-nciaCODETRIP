using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgenciaViagensApp.Data;
using AgenciaViagensApp.Models;

namespace AgenciaViagensApp.Controllers
{
    public class ClienteController : Controller
    {
        private readonly AgenciaViagensContext _context;

        public ClienteController(AgenciaViagensContext context)
        {
            _context = context;
        }

        // GET: Cliente
        public async Task<IActionResult> Index()
        {
            var clientes = await _context.Clientes.ToListAsync();
            return View(clientes);
        }

        // GET: Cliente/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _context.Clientes
                .Include(c => c.Viagens)
                .ThenInclude(v => v.Transporte)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }

        // GET: Cliente/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Cliente/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nome,Email,Telefone,CPF,DataNascimento,Endereco,Cidade,Estado,CEP")] Cliente cliente)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    cliente.DataCadastro = DateTime.Now;
                    _context.Add(cliente);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Cliente cadastrado com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    if (ex.InnerException?.Message.Contains("UNIQUE constraint failed") == true)
                    {
                        if (ex.InnerException.Message.Contains("Email"))
                        {
                            ModelState.AddModelError("Email", "Este email já está cadastrado.");
                        }
                        else if (ex.InnerException.Message.Contains("CPF"))
                        {
                            ModelState.AddModelError("CPF", "Este CPF já está cadastrado.");
                        }
                    }
                    else
                    {
                        ModelState.AddModelError("", "Erro ao salvar o cliente. Tente novamente.");
                    }
                }
            }
            return View(cliente);
        }

        // GET: Cliente/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null)
            {
                return NotFound();
            }
            return View(cliente);
        }

        // POST: Cliente/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nome,Email,Telefone,CPF,DataNascimento,Endereco,Cidade,Estado,CEP,DataCadastro")] Cliente cliente)
        {
            if (id != cliente.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cliente);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Cliente atualizado com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClienteExists(cliente.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                catch (DbUpdateException ex)
                {
                    if (ex.InnerException?.Message.Contains("UNIQUE constraint failed") == true)
                    {
                        if (ex.InnerException.Message.Contains("Email"))
                        {
                            ModelState.AddModelError("Email", "Este email já está cadastrado.");
                        }
                        else if (ex.InnerException.Message.Contains("CPF"))
                        {
                            ModelState.AddModelError("CPF", "Este CPF já está cadastrado.");
                        }
                    }
                    else
                    {
                        ModelState.AddModelError("", "Erro ao atualizar o cliente. Tente novamente.");
                    }
                }
            }
            return View(cliente);
        }

        // GET: Cliente/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _context.Clientes
                .Include(c => c.Viagens)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }

        // POST: Cliente/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cliente = await _context.Clientes
                .Include(c => c.Viagens)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (cliente != null)
            {
                if (cliente.Viagens.Any())
                {
                    TempData["ErrorMessage"] = "Não é possível excluir este cliente pois ele possui viagens cadastradas.";
                    return RedirectToAction(nameof(Delete), new { id = id });
                }

                _context.Clientes.Remove(cliente);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Cliente excluído com sucesso!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ClienteExists(int id)
        {
            return _context.Clientes.Any(e => e.Id == id);
        }
    }
}

