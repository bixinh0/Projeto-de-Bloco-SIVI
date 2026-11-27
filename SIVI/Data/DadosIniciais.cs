using System;
using System.Linq;
using SIVI.Models;

namespace SIVI.Data
{
    // Popula o banco na primeira execução com o mesmo cenário de teste do TP3:
    // contrato de 41 meses do Marcos Oliveira, que gera 7 divergências
    // (2 de desgaste natural e 5 de dano).
    public static class DadosIniciais
    {
        public static void Popular(SiviContext contexto)
        {
            // Se já tem tipo de item, o banco já foi populado antes.
            if (contexto.TiposItem.Any())
            {
                return;
            }

            // ---------- usuários ----------
            Administrador administrador = new Administrador();
            administrador.Nome = "Ana Ribeiro";
            administrador.Email = "ana.ribeiro@sivi.com";
            administrador.Cargo = "Gerente de locação";

            Vistoriador vistoriador = new Vistoriador();
            vistoriador.Nome = "Carlos Mendes";
            vistoriador.Email = "carlos.mendes@sivi.com";
            vistoriador.Registro = "VST-0042";

            contexto.Usuarios.Add(administrador);
            contexto.Usuarios.Add(vistoriador);

            // ---------- tipos de item e vida útil em meses ----------
            TipoItem pintura = NovoTipo("Pintura das paredes", 36);
            TipoItem piso = NovoTipo("Piso e rodapés", 120);
            TipoItem porta = NovoTipo("Porta e fechadura", 180);
            TipoItem janela = NovoTipo("Janela e vidros", 240);
            TipoItem bancada = NovoTipo("Bancada e cuba", 120);
            TipoItem chuveiro = NovoTipo("Chuveiro", 60);
            contexto.TiposItem.AddRange(pintura, piso, porta, janela, bancada, chuveiro);

            // ---------- imóvel e ambientes ----------
            Imovel apartamento = new Imovel();
            apartamento.Endereco = "Rua das Acácias, 120, apto 32, Pedreira/SP";
            apartamento.Tipo = "Apartamento";
            Ambiente sala = apartamento.AdicionarAmbiente("Sala");
            Ambiente cozinha = apartamento.AdicionarAmbiente("Cozinha");
            Ambiente quarto = apartamento.AdicionarAmbiente("Quarto 1");
            Ambiente banheiro = apartamento.AdicionarAmbiente("Banheiro");
            contexto.Imoveis.Add(apartamento);

            // ---------- contrato ----------
            Contrato contrato = new Contrato();
            contrato.Imovel = apartamento;
            contrato.NomeLocatario = "Marcos Oliveira";
            contrato.DataInicio = new DateTime(2022, 3, 1);
            contrato.DataTermino = new DateTime(2025, 8, 15);
            contexto.Contratos.Add(contrato);

            // ---------- vistoria de entrada ----------
            // Aqui os itens são montados direto porque os objetos ainda não têm Id
            // (o banco só gera o Id no SaveChanges). Pela tela, o caminho é Vistoria.AdicionarItem.
            Vistoria entrada = NovaVistoria(contrato, TipoVistoria.Entrada, new DateTime(2022, 2, 28), vistoriador);
            Item(entrada, sala, pintura, EstadoConservacao.Otimo, false, "");
            Item(entrada, sala, piso, EstadoConservacao.Bom, false, "");
            Item(entrada, sala, janela, EstadoConservacao.Bom, false, "");
            Item(entrada, cozinha, pintura, EstadoConservacao.Otimo, false, "");
            Item(entrada, cozinha, bancada, EstadoConservacao.Novo, false, "");
            Item(entrada, cozinha, piso, EstadoConservacao.Bom, false, "");
            Item(entrada, quarto, pintura, EstadoConservacao.Bom, false, "");
            Item(entrada, quarto, porta, EstadoConservacao.Otimo, false, "");
            Item(entrada, quarto, piso, EstadoConservacao.Bom, false, "");
            Item(entrada, banheiro, chuveiro, EstadoConservacao.Bom, false, "");
            Item(entrada, banheiro, pintura, EstadoConservacao.Bom, false, "");
            Item(entrada, banheiro, piso, EstadoConservacao.Otimo, false, "");

            // ---------- vistoria de saída ----------
            Vistoria saida = NovaVistoria(contrato, TipoVistoria.Saida, new DateTime(2025, 8, 18), vistoriador);
            Item(saida, sala, pintura, EstadoConservacao.Bom, false, "");
            Item(saida, sala, piso, EstadoConservacao.Regular, false, "");
            Item(saida, sala, janela, EstadoConservacao.Bom, false, "");
            Item(saida, cozinha, pintura, EstadoConservacao.Regular, false, "Mancha de gordura acima do fogão");
            Item(saida, cozinha, bancada, EstadoConservacao.Novo, false, "");
            Item(saida, cozinha, piso, EstadoConservacao.Bom, false, "");
            Item(saida, quarto, pintura, EstadoConservacao.Regular, false, "");
            Item(saida, quarto, porta, EstadoConservacao.Ruim, false, "Furos de prateleira e fechadura emperrada");
            Item(saida, quarto, piso, EstadoConservacao.Bom, false, "");
            Item(saida, banheiro, chuveiro, null, true, "Chuveiro retirado do imóvel");
            Item(saida, banheiro, pintura, EstadoConservacao.Bom, false, "");
            Item(saida, banheiro, piso, EstadoConservacao.Bom, false, "");

            contexto.SaveChanges();
        }

        private static TipoItem NovoTipo(string nome, int vidaUtilMeses)
        {
            TipoItem tipo = new TipoItem();
            tipo.Nome = nome;
            tipo.VidaUtilMeses = vidaUtilMeses;
            return tipo;
        }

        private static Vistoria NovaVistoria(Contrato contrato, TipoVistoria tipo, DateTime data, Vistoriador vistoriador)
        {
            Vistoria vistoria = new Vistoria();
            vistoria.Contrato = contrato;
            vistoria.Tipo = tipo;
            vistoria.DataRealizacao = data;
            vistoria.Vistoriador = vistoriador;
            contrato.Vistorias.Add(vistoria);
            return vistoria;
        }

        private static void Item(Vistoria vistoria, Ambiente ambiente, TipoItem tipo,
                                 EstadoConservacao? estado, bool ausente, string observacao)
        {
            ItemVistoria item = new ItemVistoria();
            item.Vistoria = vistoria;
            item.Ambiente = ambiente;
            item.TipoItem = tipo;
            item.Estado = estado;
            item.Ausente = ausente;
            item.Observacao = observacao;
            vistoria.Itens.Add(item);
        }
    }
}
