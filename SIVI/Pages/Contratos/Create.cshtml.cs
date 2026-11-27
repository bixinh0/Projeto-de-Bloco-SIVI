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

namespace SIVI.Pages.Contratos
{
    public class CreateModel : PageModel
    {
        private readonly SIVI.Data.SiviContext _context;

        public CreateModel(SIVI.Data.SiviContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            ViewData["ImovelId"] = new SelectList(_context.Imoveis.OrderBy(x => x.Endereco), "Id", "Endereco");
            Contrato = new Contrato();
            Contrato.DataInicio = DateTime.Today;
            Contrato.DataTermino = DateTime.Today.AddMonths(30);
            return Page();
        }

        [BindProperty]
        public Contrato Contrato { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Contrato.DataTermino <= Contrato.DataInicio)
            {
                ModelState.AddModelError("Contrato.DataTermino", "O término deve ser depois do início.");
            }

            if (!ModelState.IsValid)
            {
                ViewData["ImovelId"] = new SelectList(_context.Imoveis.OrderBy(x => x.Endereco), "Id", "Endereco");
                return Page();
            }

            _context.Contratos.Add(Contrato);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
