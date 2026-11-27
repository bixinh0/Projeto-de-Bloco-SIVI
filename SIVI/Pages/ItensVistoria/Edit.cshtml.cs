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

namespace SIVI.Pages.ItensVistoria
{
    public class EditModel : PageModel
    {
        private readonly SIVI.Data.SiviContext _context;

        public EditModel(SIVI.Data.SiviContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ItemVistoria ItemVistoria { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var itemvistoria =  await _context.ItensVistoria
                .Include(i => i.Vistoria).ThenInclude(v => v.Contrato)
                .Include(i => i.Ambiente)
                .Include(i => i.TipoItem)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (itemvistoria == null)
            {
                return NotFound();
            }
            ItemVistoria = itemvistoria;
            return Page();
        }

        // Ajuste no código gerado: só a condição muda, e ela passa por RegistrarCondicao
        // (item ausente nunca fica com estado).
        public async Task<IActionResult> OnPostAsync()
        {
            var itemvistoria = await _context.ItensVistoria.FirstOrDefaultAsync(m => m.Id == ItemVistoria.Id);
            if (itemvistoria == null)
            {
                return NotFound();
            }

            itemvistoria.RegistrarCondicao(ItemVistoria.Estado, ItemVistoria.Ausente, ItemVistoria.Observacao);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Vistorias/Details", new { id = itemvistoria.VistoriaId });
        }
    }
}
