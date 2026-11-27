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
    public class IndexModel : PageModel
    {
        private readonly SIVI.Data.SiviContext _context;

        public IndexModel(SIVI.Data.SiviContext context)
        {
            _context = context;
        }

        public IList<Imovel> Imovel { get;set; }

        public async Task OnGetAsync()
        {
            Imovel = await _context.Imoveis.ToListAsync();
        }
    }
}
