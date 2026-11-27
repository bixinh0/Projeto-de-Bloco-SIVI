using System.ComponentModel.DataAnnotations;

namespace SIVI.Models
{
    // Cada coisa que é verificada na vistoria: pintura, piso, porta...
    public class TipoItem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe o nome do item.")]
        [StringLength(100)]
        public string Nome { get; set; }

        // Quanto tempo o item costuma durar em uso normal.
        // Se o contrato durou mais que isso, o desgaste é esperado.
        [Range(1, 1200, ErrorMessage = "A vida útil deve ficar entre 1 e 1200 meses.")]
        [Display(Name = "Vida útil (meses)")]
        public int VidaUtilMeses { get; set; }
    }
}
