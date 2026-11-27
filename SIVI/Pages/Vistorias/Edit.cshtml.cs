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
    public class EditModel : PageModel
    {
        private readonly SIVI.Data.SiviContext _context;

        public EditModel(SIVI.Data.SiviContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Vistoria Vistoria { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vistoria =  await _context.Vistorias.Include(v => v.Contrato).FirstOrDefaultAsync(m => m.Id == id);
            if (vistoria == null)
            {
                return NotFound();
            }
            Vistoria = vistoria;
            ViewData["VistoriadorId"] = new SelectList(_context.Vistoriadores.OrderBy(x => x.Nome), "Id", "Nome", Vistoria.VistoriadorId);
            return Page();
        }

        // Ajuste no código gerado: só a data e o vistoriador podem ser alterados.
        // Contrato e tipo ficam fixos para não quebrar a regra de uma vistoria de cada tipo.
        public async Task<IActionResult> OnPostAsync()
        {
            var vistoria = await _context.Vistorias.FirstOrDefaultAsync(m => m.Id == Vistoria.Id);
            if (vistoria == null)
            {
                return NotFound();
            }

            vistoria.DataRealizacao = Vistoria.DataRealizacao;
            vistoria.VistoriadorId = Vistoria.VistoriadorId;
            await _context.SaveChangesAsync();

            return RedirectToPage("./Details", new { id = vistoria.Id });
        }
    }
}
