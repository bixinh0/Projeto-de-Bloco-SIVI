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
    public class IndexModel : PageModel
    {
        private readonly SIVI.Data.SiviContext _context;

        public IndexModel(SIVI.Data.SiviContext context)
        {
            _context = context;
        }

        public IList<Comparacao> Comparacao { get;set; }

        public async Task OnGetAsync()
        {
            Comparacao = await _context.Comparacoes
                .Include(c => c.Contrato)
                .Include(c => c.Administrador)
                .Include(c => c.Divergencias).ToListAsync();
        }
    }
}
