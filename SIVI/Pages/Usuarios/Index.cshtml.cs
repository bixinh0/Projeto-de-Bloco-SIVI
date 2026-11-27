using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SIVI.Data;
using SIVI.Models;

namespace SIVI.Pages.Usuarios
{
    public class IndexModel : PageModel
    {
        private readonly SIVI.Data.SiviContext _context;

        public IndexModel(SIVI.Data.SiviContext context)
        {
            _context = context;
        }

        // A lista é do tipo da classe abstrata, mas cada objeto dentro dela
        // é um Vistoriador ou um Administrador de verdade.
        public IList<Usuario> Usuario { get;set; }

        public async Task OnGetAsync()
        {
            Usuario = await _context.Usuarios.OrderBy(u => u.Nome).ToListAsync();
        }
    }
}
