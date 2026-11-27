using System.ComponentModel.DataAnnotations;

namespace SIVI.Models
{
    // Herança: o Administrador é um Usuario da imobiliária.
    // É ele quem processa a comparação e emite o laudo.
    public class Administrador : Usuario
    {
        [StringLength(100)]
        public string Cargo { get; set; }

        public override string Perfil()
        {
            return "Administrador";
        }

        public override string Descricao()
        {
            if (string.IsNullOrWhiteSpace(Cargo))
            {
                return Nome;
            }
            return Nome + " (" + Cargo + ")";
        }
    }
}
