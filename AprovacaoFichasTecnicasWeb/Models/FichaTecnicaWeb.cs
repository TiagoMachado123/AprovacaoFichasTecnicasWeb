using System.ComponentModel.DataAnnotations;

namespace AprovacaoFichasTecnicasWeb.Models 
{
    public class FichaTecnicaWeb
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string ArtigoPrincipal { get; set; }
        public string DescricaoArtigo { get; set; }
        public string Alternativa { get; set; }

        // Estados do Site: 0-Aguarda, 1-Em Aprovação, 2-Em Análise, 3-Rejeitada, 4-Aprovada
        public int EstadoWeb { get; set; }

        public string NotasGerais { get; set; }

        public DateTime DataImportacao { get; set; } = DateTime.Now;

        // Relação: Uma Ficha tem Várias Linhas
        public List<LinhaAprovacaoWeb> Linhas { get; set; }
    }
}