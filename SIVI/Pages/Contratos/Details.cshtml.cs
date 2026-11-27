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
using SIVI.Services;

namespace SIVI.Pages.Contratos
{
    public class DetailsModel : PageModel
    {
        private readonly SIVI.Data.SiviContext _context;
        private readonly ComparacaoService _comparacaoService;

        // Ajuste no código gerado: a página também recebe o serviço da regra de negócio.
        public DetailsModel(SIVI.Data.SiviContext context, ComparacaoService comparacaoService)
        {
            _context = context;
            _comparacaoService = comparacaoService;
        }

        public Contrato Contrato { get; set; }

        // Lista de administradores para escolher quem processa a comparação.
        public SelectList Administradores { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contrato = await Buscar(id.Value);
            if (contrato == null)
            {
                return NotFound();
            }
            else
            {
                Contrato = contrato;
            }
            CarregarAdministradores();
            return Page();
        }

        // Caso de uso Processar comparação: a página só chama o serviço.
        public async Task<IActionResult> OnPostProcessarAsync(int id, int? administradorId)
        {
            try
            {
                Comparacao comparacao = _comparacaoService.ProcessarComparacao(id, administradorId);
                return RedirectToPage("/Comparacoes/Details", new { id = comparacao.Id });
            }
            catch (InvalidOperationException erro)
            {
                ModelState.AddModelError(string.Empty, erro.Message);
                Contrato = await Buscar(id);
                CarregarAdministradores();
                return Page();
            }
        }

        private void CarregarAdministradores()
        {
            Administradores = new SelectList(_context.Administradores.OrderBy(a => a.Nome), "Id", "Nome");
        }

        private async Task<Contrato> Buscar(int id)
        {
            return await _context.Contratos
                .Include(c => c.Imovel)
                .Include(c => c.Vistorias).ThenInclude(v => v.Itens)
                .Include(c => c.Comparacao)
                .FirstOrDefaultAsync(m => m.Id == id);
        }
    }
}
