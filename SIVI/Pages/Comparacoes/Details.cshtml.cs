using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SIVI.Data;
using SIVI.Models;

namespace SIVI.Pages.Comparacoes
{
    public class DetailsModel : PageModel
    {
        private readonly SIVI.Data.SiviContext _context;

        public DetailsModel(SIVI.Data.SiviContext context)
        {
            _context = context;
        }

        public Comparacao Comparacao { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var comparacao = await _context.Comparacoes
                .Include(c => c.Contrato)
                .Include(c => c.Administrador)
                .Include(c => c.Divergencias)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (comparacao == null)
            {
                return NotFound();
            }
            else
            {
                Comparacao = comparacao;
            }
            return Page();
        }
    }
}
