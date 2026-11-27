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
    public class IndexModel : PageModel
    {
        private readonly SIVI.Data.SiviContext _context;

        public IndexModel(SIVI.Data.SiviContext context)
        {
            _context = context;
        }

        public IList<Vistoria> Vistoria { get;set; }

        public async Task OnGetAsync()
        {
            Vistoria = await _context.Vistorias
                .Include(v => v.Contrato)
                .Include(v => v.Vistoriador).ToListAsync();
        }
    }
}
