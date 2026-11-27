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

namespace SIVI.Pages.Ambientes
{
    public class EditModel : PageModel
    {
        private readonly SIVI.Data.SiviContext _context;

        public EditModel(SIVI.Data.SiviContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Ambiente Ambiente { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ambiente =  await _context.Ambientes.FirstOrDefaultAsync(m => m.Id == id);
            if (ambiente == null)
            {
                return NotFound();
            }
            Ambiente = ambiente;
            ViewData["ImovelId"] = new SelectList(_context.Imoveis.OrderBy(x => x.Endereco), "Id", "Endereco", Ambiente.ImovelId);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["ImovelId"] = new SelectList(_context.Imoveis.OrderBy(x => x.Endereco), "Id", "Endereco", Ambiente.ImovelId);
                return Page();
            }

            _context.Attach(Ambiente).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AmbienteExists(Ambiente.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool AmbienteExists(int id)
        {
            return _context.Ambientes.Any(e => e.Id == id);
        }
    }
}
