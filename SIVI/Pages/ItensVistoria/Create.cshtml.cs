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

namespace SIVI.Pages.ItensVistoria
{
    public class CreateModel : PageModel
    {
        private readonly SIVI.Data.SiviContext _context;

        public CreateModel(SIVI.Data.SiviContext context)
        {
            _context = context;
        }

        public IActionResult OnGet(int? vistoriaId)
        {
            ItemVistoria = new ItemVistoria();
            if (vistoriaId != null)
            {
                ItemVistoria.VistoriaId = vistoriaId.Value;
            }
            CarregarListas();
            return Page();
        }

        [BindProperty]
        public ItemVistoria ItemVistoria { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                CarregarListas();
                return Page();
            }

            // Ajuste no código gerado: o item entra pelo método da Vistoria,
            // que não deixa repetir item no mesmo ambiente e exige o estado.
            var vistoria = await _context.Vistorias
                .Include(v => v.Itens)
                .Include(v => v.Contrato).ThenInclude(c => c.Imovel).ThenInclude(i => i.Ambientes)
                .FirstOrDefaultAsync(v => v.Id == ItemVistoria.VistoriaId);
            if (vistoria == null)
            {
                return NotFound();
            }

            try
            {
                if (!vistoria.Contrato.Imovel.Ambientes.Any(a => a.Id == ItemVistoria.AmbienteId))
                {
                    throw new InvalidOperationException("Este ambiente não é do imóvel do contrato.");
                }

                vistoria.AdicionarItem(ItemVistoria.AmbienteId, ItemVistoria.TipoItemId,
                    ItemVistoria.Estado, ItemVistoria.Ausente, ItemVistoria.Observacao);
            }
            catch (InvalidOperationException erro)
            {
                ModelState.AddModelError(string.Empty, erro.Message);
                CarregarListas();
                return Page();
            }

            await _context.SaveChangesAsync();

            return RedirectToPage("/Vistorias/Details", new { id = vistoria.Id });
        }

        // Ajuste no código gerado: as listas mostram um texto legível em vez do Id.
        private void CarregarListas()
        {
            var vistorias = _context.Vistorias.Include(v => v.Contrato).ToList()
                .Select(v => new { v.Id, Texto = v.Contrato.NomeLocatario + ", " + Rotulos.TextoTipoVistoria(v.Tipo) });
            ViewData["VistoriaId"] = new SelectList(vistorias, "Id", "Texto", ItemVistoria.VistoriaId);

            // Se a vistoria já veio escolhida, mostra só os ambientes daquele imóvel.
            var consulta = _context.Ambientes.Include(a => a.Imovel).AsQueryable();
            var vistoriaAtual = _context.Vistorias.Include(v => v.Contrato).FirstOrDefault(v => v.Id == ItemVistoria.VistoriaId);
            if (vistoriaAtual != null)
            {
                int imovelId = vistoriaAtual.Contrato.ImovelId;
                consulta = consulta.Where(a => a.ImovelId == imovelId);
            }
            var ambientes = consulta.OrderBy(a => a.Id).ToList()
                .Select(a => new { a.Id, Texto = a.Imovel.Endereco + " / " + a.Nome });
            ViewData["AmbienteId"] = new SelectList(ambientes, "Id", "Texto", ItemVistoria.AmbienteId);

            ViewData["TipoItemId"] = new SelectList(_context.TiposItem.OrderBy(t => t.Nome), "Id", "Nome", ItemVistoria.TipoItemId);
        }
    }
}
