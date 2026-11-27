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
    public class DetailsModel : PageModel
    {
        private readonly SIVI.Data.SiviContext _context;

        public DetailsModel(SIVI.Data.SiviContext context)
        {
            _context = context;
        }

        public Ambiente Ambiente { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ambiente = await _context.Ambientes.Include(a => a.Imovel).FirstOrDefaultAsync(m => m.Id == id);
            if (ambiente == null)
            {
                return NotFound();
            }
            else
            {
                Ambiente = ambiente;
            }
            return Page();
        }
    }
}
