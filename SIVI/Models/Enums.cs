using System.ComponentModel.DataAnnotations;

namespace SIVI.Models
{
    // Escala de conservação em ordem crescente de desgaste.
    // O número de cada valor permite calcular quanto o item piorou:
    // basta subtrair o estado da entrada do estado da saída.
    // O [Display] é o texto que aparece na tela, com acento.
    public enum EstadoConservacao
    {
        [Display(Name = "Novo")] Novo = 0,
        [Display(Name = "Ótimo")] Otimo = 1,
        [Display(Name = "Bom")] Bom = 2,
        [Display(Name = "Regular")] Regular = 3,
        [Display(Name = "Ruim")] Ruim = 4,
        [Display(Name = "Inservível")] Inservivel = 5
    }

    public enum TipoVistoria
    {
        [Display(Name = "Entrada")] Entrada,
        [Display(Name = "Saída")] Saida
    }

    public enum Classificacao
    {
        [Display(Name = "Desgaste natural")] DesgasteNatural,
        [Display(Name = "Dano")] Dano
    }
}
