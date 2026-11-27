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
    public class CreateModel : PageModel
    {
        private readonly SIVI.Data.SiviContext _context;

        public CreateModel(SIVI.Data.SiviContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Imovel Imovel { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Imoveis.Add(Imovel);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
