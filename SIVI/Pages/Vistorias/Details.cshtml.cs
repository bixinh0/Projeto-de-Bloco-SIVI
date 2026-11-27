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

namespace SIVI.Pages.Vistorias
{
    public class DetailsModel : PageModel
    {
        private readonly SIVI.Data.SiviContext _context;
        private readonly BuscaService _busca;

        public DetailsModel(SIVI.Data.SiviContext context, BuscaService busca)
        {
            _context = context;
            _busca = busca;
        }

        public Vistoria Vistoria { get; set; }

        // Só é carregada na vistoria de saída, para mostrar como cada item estava na entrada.
        public Vistoria Entrada { get; set; }

        // Recebe uma linha por item da tabela da vistoria de saída.
        [BindProperty]
        public List<CondicaoItem> Condicoes { get; set; }

        public class CondicaoItem
        {
            public int ItemId { get; set; }
            public string Condicao { get; set; }
            public string Observacao { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vistoria = await Buscar(id.Value);
            if (vistoria == null)
            {
                return NotFound();
            }
            else
            {
                Vistoria = vistoria;
            }

            if (Vistoria.Tipo == TipoVistoria.Saida)
            {
                Entrada = _busca.BuscarVistoria(Vistoria.ContratoId, TipoVistoria.Entrada);
            }
            return Page();
        }

        // Vistoria de saída: grava de uma vez a condição escolhida para cada item.
        public async Task<IActionResult> OnPostSalvarCondicoesAsync(int id)
        {
            var vistoria = await Buscar(id);
            if (vistoria == null)
            {
                return NotFound();
            }

            if (Condicoes != null)
            {
                foreach (CondicaoItem linha in Condicoes)
                {
                    ItemVistoria item = vistoria.Itens.FirstOrDefault(i => i.Id == linha.ItemId);
                    if (item == null)
                    {
                        continue;
                    }

                    bool ausente = linha.Condicao == "Ausente";
                    EstadoConservacao? estado = null;

                    EstadoConservacao lido;
                    if (!ausente && Enum.TryParse(linha.Condicao, out lido) && Enum.IsDefined(lido))
                    {
                        estado = lido;
                    }

                    item.RegistrarCondicao(estado, ausente, linha.Observacao);
                }
            }

            await _context.SaveChangesAsync();
            return RedirectToPage("./Details", new { id = id });
        }

        // Texto de como o item estava na vistoria de entrada.
        public string SituacaoNaEntrada(ItemVistoria itemSaida)
        {
            if (Entrada == null)
            {
                return "-";
            }

            ItemVistoria itemEntrada = _busca.BuscarItemCorrespondente(Entrada, itemSaida);
            if (itemEntrada == null)
            {
                return "-";
            }
            return itemEntrada.TextoSituacao();
        }

        // Opções da caixa de condição de um item, já com a escolha atual marcada.
        public List<SelectListItem> OpcoesCondicao(ItemVistoria item)
        {
            List<SelectListItem> opcoes = new List<SelectListItem>();
            opcoes.Add(new SelectListItem("Escolha...", "", !item.EstaPreenchido()));

            foreach (EstadoConservacao estado in Enum.GetValues<EstadoConservacao>())
            {
                bool escolhido = !item.Ausente && item.Estado == estado;
                opcoes.Add(new SelectListItem(Rotulos.TextoEstado(estado), estado.ToString(), escolhido));
            }

            opcoes.Add(new SelectListItem("Ausente", "Ausente", item.Ausente));
            return opcoes;
        }

        private async Task<Vistoria> Buscar(int id)
        {
            return await _context.Vistorias
                .Include(v => v.Contrato)
                .Include(v => v.Vistoriador)
                .Include(v => v.Itens).ThenInclude(i => i.Ambiente)
                .Include(v => v.Itens).ThenInclude(i => i.TipoItem)
                .FirstOrDefaultAsync(m => m.Id == id);
        }
    }
}
