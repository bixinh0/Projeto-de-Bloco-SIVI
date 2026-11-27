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

namespace SIVI.Pages.Imoveis
{
    public class DeleteModel : PageModel
    {
        private readonly SIVI.Data.SiviContext _context;

        public DeleteModel(SIVI.Data.SiviContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Imovel Imovel { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var imovel = await _context.Imoveis.FirstOrDefaultAsync(m => m.Id == id);

            if (imovel == null)
            {
                return NotFound();
            }
            else
            {
                Imovel = imovel;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Ajuste no código gerado: imóvel com contrato não pode ser apagado
            // (é o DeleteBehavior.Restrict configurado no SiviContext).
            if (await _context.Contratos.AnyAsync(c => c.ImovelId == id))
            {
                ModelState.AddModelError(string.Empty, "Este imóvel tem contrato e não pode ser excluído.");
                Imovel = await _context.Imoveis.FirstOrDefaultAsync(m => m.Id == id);
                return Page();
            }

            var imovel = await _context.Imoveis.FindAsync(id);
            if (imovel != null)
            {
                Imovel = imovel;
                _context.Imoveis.Remove(Imovel);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
