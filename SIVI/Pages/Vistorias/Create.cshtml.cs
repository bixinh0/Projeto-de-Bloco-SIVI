using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SIVI.Data;
using SIVI.Models;

namespace SIVI.Pages.Vistorias
{
    public class CreateModel : PageModel
    {
        private readonly SIVI.Data.SiviContext _context;

        public CreateModel(SIVI.Data.SiviContext context)
        {
            _context = context;
        }

        public IActionResult OnGet(int? contratoId)
        {
            ViewData["ContratoId"] = new SelectList(_context.Contratos.OrderBy(x => x.NomeLocatario), "Id", "NomeLocatario", contratoId);
            Vistoria = new Vistoria();
            Vistoria.DataRealizacao = DateTime.Today;
            ViewData["VistoriadorId"] = new SelectList(_context.Vistoriadores.OrderBy(x => x.Nome), "Id", "Nome", Vistoria.VistoriadorId);
            return Page();
        }

        [BindProperty]
        public Vistoria Vistoria { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["ContratoId"] = new SelectList(_context.Contratos.OrderBy(x => x.NomeLocatario), "Id", "NomeLocatario", Vistoria.ContratoId);
                ViewData["VistoriadorId"] = new SelectList(_context.Vistoriadores.OrderBy(x => x.Nome), "Id", "Nome", Vistoria.VistoriadorId);
                return Page();
            }

            // Ajuste no código gerado: a vistoria nasce pelo método do Contrato,
            // que não deixa repetir o tipo e, na saída, já copia os itens da entrada.
            var contrato = await _context.Contratos
                .Include(c => c.Vistorias).ThenInclude(v => v.Itens)
                .FirstOrDefaultAsync(c => c.Id == Vistoria.ContratoId);
            if (contrato == null)
            {
                return NotFound();
            }

            Vistoria nova;
            try
            {
                nova = contrato.RegistrarVistoria(Vistoria.Tipo, Vistoria.DataRealizacao, Vistoria.VistoriadorId);
            }
            catch (InvalidOperationException erro)
            {
                ModelState.AddModelError(string.Empty, erro.Message);
                ViewData["ContratoId"] = new SelectList(_context.Contratos.OrderBy(x => x.NomeLocatario), "Id", "NomeLocatario", Vistoria.ContratoId);
                ViewData["VistoriadorId"] = new SelectList(_context.Vistoriadores.OrderBy(x => x.Nome), "Id", "Nome", Vistoria.VistoriadorId);
                return Page();
            }

            await _context.SaveChangesAsync();

            return RedirectToPage("./Details", new { id = nova.Id });
        }
    }
}
