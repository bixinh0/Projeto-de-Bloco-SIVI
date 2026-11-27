using System.ComponentModel.DataAnnotations;

namespace SIVI.Models
{
    // Cômodo do imóvel, como sala, cozinha ou quarto.
    public class Ambiente
    {
        public int Id { get; set; }

        [Display(Name = "Imóvel")]
        public int ImovelId { get; set; }

        [Display(Name = "Imóvel")]
        public Imovel Imovel { get; set; }

        [Required(ErrorMessage = "Informe o nome do ambiente.")]
        [StringLength(80)]
        public string Nome { get; set; }
    }
}
