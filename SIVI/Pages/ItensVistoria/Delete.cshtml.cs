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
    public class DeleteModel : PageModel
    {
        private readonly SIVI.Data.SiviContext _context;

        public DeleteModel(SIVI.Data.SiviContext context)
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

            var itemvistoria = await _context.ItensVistoria
                .Include(i => i.Vistoria).ThenInclude(v => v.Contrato)
                .Include(i => i.Ambiente)
                .Include(i => i.TipoItem).FirstOrDefaultAsync(m => m.Id == id);

            if (itemvistoria == null)
            {
                return NotFound();
            }
            else
            {
                ItemVistoria = itemvistoria;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var itemvistoria = await _context.ItensVistoria.FindAsync(id);
            if (itemvistoria != null)
            {
                ItemVistoria = itemvistoria;
                _context.ItensVistoria.Remove(ItemVistoria);
                await _context.SaveChangesAsync();
                return RedirectToPage("/Vistorias/Details", new { id = itemvistoria.VistoriaId });
            }

            return RedirectToPage("/Vistorias/Index");
        }
    }
}
