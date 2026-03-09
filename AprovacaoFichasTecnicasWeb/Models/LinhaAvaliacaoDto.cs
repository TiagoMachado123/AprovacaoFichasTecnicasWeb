namespace AprovacaoFichasTecnicasWeb.Models
{
    public class LinhaAvaliacaoDto
    {
        public int LinhaId { get; set; }
        public int Decisao { get; set; } // 1 - Aprovado, 2 - Rejeitado
        public string Justificacao { get; set; }
    }
}