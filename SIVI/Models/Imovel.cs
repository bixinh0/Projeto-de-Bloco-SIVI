using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SIVI.Models
{
    public class Imovel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe o endereço.")]
        [StringLength(200)]
        [Display(Name = "Endereço")]
        public string Endereco { get; set; }

        [StringLength(50)]
        public string Tipo { get; set; }

        public List<Ambiente> Ambientes { get; set; }

        public Imovel()
        {
            Ambientes = new List<Ambiente>();
        }

        // Composição: o ambiente só nasce dentro de um imóvel.
        // A regra "nome obrigatório e sem repetir" fica aqui, na própria classe.
        public Ambiente AdicionarAmbiente(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
            {
                throw new InvalidOperationException("Informe o nome do ambiente.");
            }

            foreach (Ambiente existente in Ambientes)
            {
                if (string.Equals(existente.Nome, nome.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException("Este imóvel já tem um ambiente chamado " + nome.Trim() + ".");
                }
            }

            Ambiente novo = new Ambiente();
            novo.Nome = nome.Trim();
            novo.Imovel = this;
            Ambientes.Add(novo);
            return novo;
        }
    }
}
