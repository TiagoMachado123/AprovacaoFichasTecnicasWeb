using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace AprovacaoFichasTecnicasWeb.Models
{
    public class LinhaAprovacaoWeb
    {
        [Key]
        public int Id { get; set; }

        // Chave Estrangeira para ligar ao Cabeçalho
        public int FichaTecnicaWebId { get; set; }
        [ForeignKey("FichaTecnicaWebId")]
        public FichaTecnicaWeb FichaTecnica { get; set; }

        public string Operacao { get; set; }
        public string Componente { get; set; }
        public string DescricaoComponente { get; set; }
        public double Quantidade { get; set; }
        public string Unidade { get; set; }

        // Estado da Linha: 0-Aguarda, 1-Aprovado, 2-Rejeitado, 3-Reavaliação
        public int EstadoAprovacao { get; set; }

        public string JustificacaoRejeicao { get; set; } // Obrigatório se Estado for 2

        public string UtilizadorAprovacao { get; set; } // Quem aprovou/rejeitou
        public DateTime? DataHoraAprovacao { get; set; }
    }
}