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
    public class DeleteModel : PageModel
    {
        private readonly SIVI.Data.SiviContext _context;

        public DeleteModel(SIVI.Data.SiviContext context)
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

            var vistoria = await _context.Vistorias.Include(v => v.Contrato).Include(v => v.Vistoriador).FirstOrDefaultAsync(m => m.Id == id);

            if (vistoria == null)
            {
                return NotFound();
            }
            else
            {
                Vistoria = vistoria;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vistoria = await _context.Vistorias.FindAsync(id);
            if (vistoria != null)
            {
                Vistoria = vistoria;
                _context.Vistorias.Remove(Vistoria);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
