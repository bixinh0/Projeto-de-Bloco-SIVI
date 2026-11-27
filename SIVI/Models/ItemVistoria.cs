using System.ComponentModel.DataAnnotations;

namespace SIVI.Models
{
    // Avaliação de um item dentro de um ambiente, em uma vistoria.
    // Exemplo: "Sala / Pintura das paredes = Bom".
    public class ItemVistoria
    {
        public int Id { get; set; }

        [Display(Name = "Vistoria")]
        public int VistoriaId { get; set; }

        [Display(Name = "Vistoria")]
        public Vistoria Vistoria { get; set; }

        [Display(Name = "Ambiente")]
        public int AmbienteId { get; set; }
        public Ambiente Ambiente { get; set; }

        [Display(Name = "Item")]
        public int TipoItemId { get; set; }

        [Display(Name = "Item")]
        public TipoItem TipoItem { get; set; }

        // Fica vazio quando o item está ausente
        // ou quando ainda não foi avaliado na vistoria de saída.
        public EstadoConservacao? Estado { get; set; }

        // O item não foi encontrado no imóvel.
        public bool Ausente { get; set; }

        [StringLength(500)]
        [Display(Name = "Observação")]
        public string Observacao { get; set; }

        // Encapsulamento: a condição do item só muda por aqui.
        // Item ausente nunca fica com estado.
        public void RegistrarCondicao(EstadoConservacao? estado, bool ausente, string observacao)
        {
            Ausente = ausente;

            if (ausente)
            {
                Estado = null;
            }
            else
            {
                Estado = estado;
            }

            if (observacao == null)
            {
                Observacao = "";
            }
            else
            {
                Observacao = observacao.Trim();
            }
        }

        // O item já tem uma condição escolhida (um estado ou ausente).
        public bool EstaPreenchido()
        {
            return Ausente || Estado.HasValue;
        }

        // Quantos níveis o item piorou da entrada para a saída.
        // Zero ou negativo significa que não houve piora.
        public int CalcularDegradacao(ItemVistoria itemDaSaida)
        {
            if (!Estado.HasValue || !itemDaSaida.Estado.HasValue)
            {
                return 0;
            }

            int nivelEntrada = (int)Estado.Value;
            int nivelSaida = (int)itemDaSaida.Estado.Value;
            return nivelSaida - nivelEntrada;
        }

        public string TextoSituacao()
        {
            if (Ausente)
            {
                return "Ausente";
            }
            if (!Estado.HasValue)
            {
                return "Pendente";
            }
            return Rotulos.TextoEstado(Estado);
        }
    }
}
