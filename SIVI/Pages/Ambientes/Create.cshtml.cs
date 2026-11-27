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
    public class CreateModel : PageModel
    {
        private readonly SIVI.Data.SiviContext _context;

        public CreateModel(SIVI.Data.SiviContext context)
        {
            _context = context;
        }

        public IActionResult OnGet(int? imovelId)
        {
            ViewData["ImovelId"] = new SelectList(_context.Imoveis.OrderBy(x => x.Endereco), "Id", "Endereco", imovelId);
            return Page();
        }

        [BindProperty]
        public Ambiente Ambiente { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["ImovelId"] = new SelectList(_context.Imoveis.OrderBy(x => x.Endereco), "Id", "Endereco");
                return Page();
            }

            // Ajuste no código gerado: o ambiente nasce pelo método do Imovel,
            // que não deixa nome vazio nem repetido no mesmo imóvel.
            var imovel = await _context.Imoveis.Include(i => i.Ambientes).FirstOrDefaultAsync(i => i.Id == Ambiente.ImovelId);
            if (imovel == null)
            {
                return NotFound();
            }

            try
            {
                imovel.AdicionarAmbiente(Ambiente.Nome);
            }
            catch (InvalidOperationException erro)
            {
                ModelState.AddModelError(string.Empty, erro.Message);
                ViewData["ImovelId"] = new SelectList(_context.Imoveis.OrderBy(x => x.Endereco), "Id", "Endereco", Ambiente.ImovelId);
                return Page();
            }

            await _context.SaveChangesAsync();

            return RedirectToPage("/Imoveis/Details", new { id = imovel.Id });
        }
    }
}
