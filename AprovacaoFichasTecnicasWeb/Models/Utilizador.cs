using System.ComponentModel.DataAnnotations;

namespace AprovacaoFichasTecnicasWeb.Models
{
    public class Utilizador
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; } 

        public string Perfil { get; set; } // Ex: "Admin", "Engenheiro", "Operador"

        // Exemplo simples de permissões separadas por vírgula: "Corte,Soldadura,Embalamento"
        public string OperacoesPermitidas { get; set; }
    }
}