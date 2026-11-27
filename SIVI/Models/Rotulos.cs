namespace SIVI.Models
{
    // Texto de cada valor das listas para mostrar na tela.
    // No código e no banco os valores ficam sem acento.
    public static class Rotulos
    {
        public static string TextoEstado(EstadoConservacao? estado)
        {
            if (!estado.HasValue)
            {
                return "-";
            }

            switch (estado.Value)
            {
                case EstadoConservacao.Novo: return "Novo";
                case EstadoConservacao.Otimo: return "Ótimo";
                case EstadoConservacao.Bom: return "Bom";
                case EstadoConservacao.Regular: return "Regular";
                case EstadoConservacao.Ruim: return "Ruim";
                case EstadoConservacao.Inservivel: return "Inservível";
            }
            return estado.Value.ToString();
        }

        public static string TextoTipoVistoria(TipoVistoria tipo)
        {
            if (tipo == TipoVistoria.Entrada)
            {
                return "Entrada";
            }
            return "Saída";
        }

        public static string TextoClassificacao(Classificacao classificacao)
        {
            if (classificacao == Classificacao.Dano)
            {
                return "Dano";
            }
            return "Desgaste natural";
        }
    }
}
