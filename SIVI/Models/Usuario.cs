using System.ComponentModel.DataAnnotations;

namespace SIVI.Models
{
    // Classe abstrata: guarda o que é comum a quem usa o sistema.
    // Nunca existe um "Usuario" puro, só Vistoriador ou Administrador.
    public abstract class Usuario
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe o nome.")]
        [StringLength(100)]
        public string Nome { get; set; }

        [Required(ErrorMessage = "Informe o e-mail.")]
        [StringLength(150)]
        [Display(Name = "E-mail")]
        public string Email { get; set; }

        // Cada subclasse responde do seu jeito (polimorfismo).
        public abstract string Perfil();

        // As subclasses podem trocar este texto (override).
        public virtual string Descricao()
        {
            return Nome;
        }
    }
}
