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
    public class DetailsModel : PageModel
    {
        private readonly SIVI.Data.SiviContext _context;

        public DetailsModel(SIVI.Data.SiviContext context)
        {
            _context = context;
        }

        public Imovel Imovel { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var imovel = await _context.Imoveis.Include(i => i.Ambientes).FirstOrDefaultAsync(m => m.Id == id);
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
    }
}
