using System.Linq;
using Microsoft.EntityFrameworkCore;
using SIVI.Data;
using SIVI.Models;

namespace SIVI.Services
{
    // Responsável só por buscar as vistorias e seus itens no banco.
    // Separar a busca da regra deixa cada classe com uma única responsabilidade.
    public class BuscaService
    {
        private readonly SiviContext contexto;

        public BuscaService(SiviContext contexto)
        {
            this.contexto = contexto;
        }

        // Traz a vistoria do contrato já com os itens, ambientes e tipos de item.
        public Vistoria BuscarVistoria(int contratoId, TipoVistoria tipo)
        {
            return contexto.Vistorias
                .Include(v => v.Itens).ThenInclude(i => i.Ambiente)
                .Include(v => v.Itens).ThenInclude(i => i.TipoItem)
                .FirstOrDefault(v => v.ContratoId == contratoId && v.Tipo == tipo);
        }

        // Acha na vistoria de saída o mesmo item (mesmo ambiente e mesmo tipo) da entrada.
        public ItemVistoria BuscarItemCorrespondente(Vistoria saida, ItemVistoria itemEntrada)
        {
            foreach (ItemVistoria item in saida.Itens)
            {
                if (item.AmbienteId == itemEntrada.AmbienteId && item.TipoItemId == itemEntrada.TipoItemId)
                {
                    return item;
                }
            }
            return null;
        }
    }
}
