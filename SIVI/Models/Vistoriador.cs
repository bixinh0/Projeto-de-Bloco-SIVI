using System.ComponentModel.DataAnnotations;

namespace SIVI.Models
{
    // Herança: o Vistoriador é um Usuario, com um dado a mais.
    // É ele quem faz as vistorias.
    public class Vistoriador : Usuario
    {
        [StringLength(50)]
        public string Registro { get; set; }

        public override string Perfil()
        {
            return "Vistoriador";
        }

        public override string Descricao()
        {
            if (string.IsNullOrWhiteSpace(Registro))
            {
                return Nome;
            }
            return Nome + " (registro " + Registro + ")";
        }
    }
}
