using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SIVI.Models
{
    // Acordo de locação entre o dono do imóvel e o inquilino.
    public class Contrato
    {
        public int Id { get; set; }

        [Display(Name = "Imóvel")]
        public int ImovelId { get; set; }

        [Display(Name = "Imóvel")]
        public Imovel Imovel { get; set; }

        [Required(ErrorMessage = "Informe o nome do locatário.")]
        [StringLength(150)]
        [Display(Name = "Locatário")]
        public string NomeLocatario { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Início")]
        public DateTime DataInicio { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Término")]
        public DateTime DataTermino { get; set; }

        // Um contrato tem no máximo duas vistorias: entrada e saída.
        public List<Vistoria> Vistorias { get; set; }

        // E no máximo um resultado de comparação (o laudo).
        public Comparacao Comparacao { get; set; }

        public Contrato()
        {
            Vistorias = new List<Vistoria>();
        }

        // Duração do contrato em meses completos.
        // É esse número que a regra compara com a vida útil do item.
        public int DuracaoMeses()
        {
            int meses = (DataTermino.Year - DataInicio.Year) * 12;
            meses = meses + (DataTermino.Month - DataInicio.Month);

            if (DataTermino.Day < DataInicio.Day)
            {
                meses = meses - 1;
            }

            if (meses < 0)
            {
                meses = 0;
            }
            return meses;
        }

        public Vistoria BuscarVistoria(TipoVistoria tipo)
        {
            foreach (Vistoria vistoria in Vistorias)
            {
                if (vistoria.Tipo == tipo)
                {
                    return vistoria;
                }
            }
            return null;
        }

        // Cria a vistoria dentro do contrato.
        // Regras: não pode haver duas vistorias do mesmo tipo,
        // e a saída nasce com a mesma lista de itens da entrada.
        public Vistoria RegistrarVistoria(TipoVistoria tipo, DateTime data, int? vistoriadorId)
        {
            if (BuscarVistoria(tipo) != null)
            {
                throw new InvalidOperationException(
                    "Este contrato já tem vistoria de " + Rotulos.TextoTipoVistoria(tipo).ToLower() + ".");
            }

            Vistoria vistoria = new Vistoria();
            vistoria.Tipo = tipo;
            vistoria.DataRealizacao = data;
            vistoria.VistoriadorId = vistoriadorId;
            vistoria.Contrato = this;

            if (tipo == TipoVistoria.Saida)
            {
                Vistoria entrada = BuscarVistoria(TipoVistoria.Entrada);
                if (entrada == null || entrada.Itens.Count == 0)
                {
                    throw new InvalidOperationException(
                        "Registre a vistoria de entrada e lance os itens antes de abrir a saída.");
                }
                vistoria.CopiarItensDa(entrada);
            }

            Vistorias.Add(vistoria);
            return vistoria;
        }
    }
}
