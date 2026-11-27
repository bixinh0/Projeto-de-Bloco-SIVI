using System.ComponentModel.DataAnnotations;

namespace SIVI.Models
{
    // Diferença encontrada em um item entre as duas vistorias, já classificada.
    // Os nomes e estados ficam gravados como texto porque o laudo é um registro:
    // se alguém mudar a vistoria depois, o laudo emitido continua igual.
    public class Divergencia
    {
        public int Id { get; set; }

        public int ComparacaoId { get; set; }
        public Comparacao Comparacao { get; set; }

        [StringLength(80)]
        public string Ambiente { get; set; }

        [StringLength(100)]
        public string Item { get; set; }

        [StringLength(30)]
        [Display(Name = "Entrada")]
        public string EstadoEntrada { get; set; }

        [StringLength(30)]
        [Display(Name = "Saída")]
        public string EstadoSaida { get; set; }

        [Display(Name = "Níveis de piora")]
        public int NiveisDegradacao { get; set; }
        [Display(Name = "Classificação")]
        public Classificacao Classificacao { get; set; }

        [StringLength(500)]
        public string Justificativa { get; set; }

        public bool EhDano()
        {
            return Classificacao == Classificacao.Dano;
        }
    }
}
