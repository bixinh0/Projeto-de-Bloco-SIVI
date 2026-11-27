using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SIVI.Models
{
    // Registro do estado do imóvel em um momento: na entrada ou na saída do inquilino.
    public class Vistoria
    {
        public int Id { get; set; }

        [Display(Name = "Contrato")]
        public int ContratoId { get; set; }

        [Display(Name = "Contrato")]
        public Contrato Contrato { get; set; }

        public TipoVistoria Tipo { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Data")]
        public DateTime DataRealizacao { get; set; }

        // Quem fez a vistoria.
        [Display(Name = "Vistoriador")]
        public int? VistoriadorId { get; set; }

        [Display(Name = "Vistoriador")]
        public Vistoriador Vistoriador { get; set; }

        public List<ItemVistoria> Itens { get; set; }

        public Vistoria()
        {
            Itens = new List<ItemVistoria>();
        }

        // Usado na vistoria de entrada: o item só entra passando por estas regras.
        public ItemVistoria AdicionarItem(int ambienteId, int tipoItemId,
                                          EstadoConservacao? estado, bool ausente, string observacao)
        {
            foreach (ItemVistoria existente in Itens)
            {
                if (existente.AmbienteId == ambienteId && existente.TipoItemId == tipoItemId)
                {
                    throw new InvalidOperationException("Este item já foi registrado neste ambiente.");
                }
            }

            if (!ausente && !estado.HasValue)
            {
                throw new InvalidOperationException("Informe o estado do item ou marque como ausente.");
            }

            ItemVistoria item = new ItemVistoria();
            item.AmbienteId = ambienteId;
            item.TipoItemId = tipoItemId;
            item.RegistrarCondicao(estado, ausente, observacao);
            item.Vistoria = this;
            Itens.Add(item);
            return item;
        }

        // Usado na vistoria de saída: copia a lista de itens da entrada,
        // ainda sem condição, para o vistoriador só escolher o estado de cada um.
        // Assim os dois lados da comparação têm exatamente os mesmos itens.
        public void CopiarItensDa(Vistoria entrada)
        {
            foreach (ItemVistoria itemEntrada in entrada.Itens)
            {
                ItemVistoria item = new ItemVistoria();
                item.AmbienteId = itemEntrada.AmbienteId;
                item.TipoItemId = itemEntrada.TipoItemId;
                item.RegistrarCondicao(null, false, "");
                item.Vistoria = this;
                Itens.Add(item);
            }
        }

        // Quantos itens ainda estão sem condição escolhida.
        public int TotalPendentes()
        {
            int total = 0;
            foreach (ItemVistoria item in Itens)
            {
                if (!item.EstaPreenchido())
                {
                    total = total + 1;
                }
            }
            return total;
        }
    }
}
