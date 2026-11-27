using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SIVI.Models
{
    // Resultado do confronto entre a vistoria de entrada e a de saída.
    // É o laudo: guarda todas as divergências já classificadas.
    public class Comparacao
    {
        public int Id { get; set; }

        // Relação um para um com o contrato.
        [Display(Name = "Contrato")]
        public int ContratoId { get; set; }

        [Display(Name = "Contrato")]
        public Contrato Contrato { get; set; }

        [Display(Name = "Processada em")]
        public DateTime DataProcessamento { get; set; }

        [Display(Name = "Duração considerada (meses)")]
        public int DuracaoContratoMeses { get; set; }

        // Quem pediu a comparação.
        [Display(Name = "Administrador")]
        public int? AdministradorId { get; set; }

        [Display(Name = "Administrador")]
        public Administrador Administrador { get; set; }

        public List<Divergencia> Divergencias { get; set; }

        public Comparacao()
        {
            Divergencias = new List<Divergencia>();
        }

        public int TotalDeDanos()
        {
            int total = 0;
            foreach (Divergencia divergencia in Divergencias)
            {
                if (divergencia.EhDano())
                {
                    total = total + 1;
                }
            }
            return total;
        }

        public int TotalDeDesgastes()
        {
            return Divergencias.Count - TotalDeDanos();
        }
    }
}
