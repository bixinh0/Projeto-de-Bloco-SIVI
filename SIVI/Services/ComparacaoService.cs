using System;
using System.Linq;
using SIVI.Data;
using SIVI.Models;

namespace SIVI.Services
{
    // Onde mora a regra de negócio principal do SIVI:
    // decidir se a diferença entre as duas vistorias é desgaste natural ou dano.
    public class ComparacaoService
    {
        private readonly SiviContext contexto;
        private readonly BuscaService busca;

        public ComparacaoService(SiviContext contexto, BuscaService busca)
        {
            this.contexto = contexto;
            this.busca = busca;
        }

        // Caso de uso "Processar comparação" (diagrama de sequência do TP4).
        public Comparacao ProcessarComparacao(int contratoId, int? administradorId)
        {
            Contrato contrato = contexto.Contratos.FirstOrDefault(c => c.Id == contratoId);
            if (contrato == null)
            {
                throw new InvalidOperationException("Contrato não encontrado.");
            }

            Vistoria entrada = busca.BuscarVistoria(contratoId, TipoVistoria.Entrada);
            Vistoria saida = busca.BuscarVistoria(contratoId, TipoVistoria.Saida);

            // RN03: precisa existir a vistoria de entrada e a de saída.
            if (entrada == null || saida == null)
            {
                throw new InvalidOperationException(
                    "A comparação só pode ser feita com as duas vistorias registradas (RN03).");
            }

            // Todos os itens da saída precisam ter a condição escolhida.
            if (saida.TotalPendentes() > 0)
            {
                throw new InvalidOperationException(
                    "Ainda há " + saida.TotalPendentes() + " item(ns) pendente(s) na vistoria de saída.");
            }

            // Se já existia um laudo, ele é apagado e gerado de novo.
            // São dois SaveChanges porque o contrato só pode ter uma comparação por vez.
            Comparacao anterior = contexto.Comparacoes.FirstOrDefault(c => c.ContratoId == contratoId);
            if (anterior != null)
            {
                contexto.Comparacoes.Remove(anterior);
                contexto.SaveChanges();
            }

            int duracao = contrato.DuracaoMeses();

            Comparacao comparacao = new Comparacao();
            comparacao.ContratoId = contratoId;
            comparacao.DataProcessamento = DateTime.Now;
            comparacao.DuracaoContratoMeses = duracao;
            comparacao.AdministradorId = administradorId;

            // Percorre cada item da entrada e procura o mesmo item na saída.
            foreach (ItemVistoria itemEntrada in entrada.Itens.OrderBy(i => i.AmbienteId).ThenBy(i => i.Id))
            {
                ItemVistoria itemSaida = busca.BuscarItemCorrespondente(saida, itemEntrada);
                if (itemSaida == null)
                {
                    continue;
                }

                Divergencia divergencia = Comparar(itemEntrada, itemSaida, duracao);
                if (divergencia != null)
                {
                    comparacao.Divergencias.Add(divergencia);
                }
            }

            contexto.Comparacoes.Add(comparacao);
            contexto.SaveChanges();
            return comparacao;
        }

        // Compara um item da entrada com o mesmo item da saída.
        // Devolve a divergência encontrada, ou null quando o item não piorou.
        public Divergencia Comparar(ItemVistoria itemEntrada, ItemVistoria itemSaida, int duracaoContrato)
        {
            // Item que já faltava na entrada não tem como piorar.
            if (itemEntrada.Ausente || !itemEntrada.Estado.HasValue)
            {
                return null;
            }

            // RN07: item que sumiu do imóvel é sempre dano.
            if (itemSaida.Ausente)
            {
                return Montar(itemEntrada, itemSaida, 0, Classificacao.Dano,
                    "Item não foi localizado na vistoria de saída.");
            }

            int degradacao = itemEntrada.CalcularDegradacao(itemSaida);

            // RN08: item igual ou melhor do que estava, não há divergência.
            if (degradacao <= 0)
            {
                return null;
            }

            int vidaUtil = itemEntrada.TipoItem.VidaUtilMeses;

            // RN06: piorou dois níveis ou mais, não dá para explicar por uso normal.
            if (degradacao >= 2)
            {
                return Montar(itemEntrada, itemSaida, degradacao, Classificacao.Dano,
                    "Piora de " + degradacao + " níveis, incompatível com o uso normal do imóvel.");
            }

            // RN05: piorou um nível e o contrato durou pelo menos a vida útil do item.
            if (duracaoContrato >= vidaUtil)
            {
                return Montar(itemEntrada, itemSaida, degradacao, Classificacao.DesgasteNatural,
                    "Piora de 1 nível em contrato de " + duracaoContrato
                    + " meses, compatível com a vida útil de " + vidaUtil + " meses.");
            }

            // Piorou um nível antes do tempo esperado para aquele item.
            return Montar(itemEntrada, itemSaida, degradacao, Classificacao.Dano,
                "Piora de 1 nível em contrato de " + duracaoContrato
                + " meses, abaixo da vida útil de " + vidaUtil + " meses.");
        }

        private Divergencia Montar(ItemVistoria itemEntrada, ItemVistoria itemSaida, int niveis,
                                   Classificacao classificacao, string justificativa)
        {
            Divergencia divergencia = new Divergencia();
            divergencia.Ambiente = itemEntrada.Ambiente.Nome;
            divergencia.Item = itemEntrada.TipoItem.Nome;
            divergencia.EstadoEntrada = itemEntrada.TextoSituacao();
            divergencia.EstadoSaida = itemSaida.TextoSituacao();
            divergencia.NiveisDegradacao = niveis;
            divergencia.Classificacao = classificacao;
            divergencia.Justificativa = justificativa;
            return divergencia;
        }
    }
}
