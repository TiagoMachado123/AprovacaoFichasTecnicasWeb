using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AprovacaoFichasTecnicasWeb.Models
{
    [Table("Artigo")]
    public class ArtigoPrimavera
    {
        [Key]
        public string Artigo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string CodBarras { get; set; } = string.Empty;
        public string UnidadeBase { get; set; } = string.Empty;
        public int EstadoPrimavera { get; set; } // Estado 0, 1, 2, 3, 4
    }

    [Table("GPR_ArtigoOperacoes")]
    public class GprArtigoOperacao
    {
        [Key]
        public Guid IDOperacao { get; set; }
        public string Artigo { get; set; } = string.Empty;
        public string Alternativa { get; set; } = string.Empty;
        public string Operacao { get; set; } = string.Empty;
        public string OperacaoProducao { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public decimal TempoOperacao { get; set; }
    }

    [Table("GPR_ArtigoComponentes")]
    public class GprArtigoComponente
    {
        [Key]
        public Guid IDComponente { get; set; }
        public string Artigo { get; set; } = string.Empty;
        public Guid IDOperacao { get; set; }
        public string Componente { get; set; } = string.Empty;
        public decimal Consumo { get; set; }
        public decimal ConsumoPor { get; set; }
    }
}