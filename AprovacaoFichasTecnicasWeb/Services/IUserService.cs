namespace AprovacaoFichasTecnicasWeb.Services
{
    public interface IUserService
    {
        string ObterUtilizadorAtual();
        bool TemPermissao(string funcionalidade);
    }

    public class DummyUserService : IUserService
    {
        public string ObterUtilizadorAtual()
        {
            return "Estagiario.Admin"; // Simulamos que tu estás logado
        }

        public bool TemPermissao(string funcionalidade)
        {
            return true; // Para testes, tens acesso a tudo!
        }
    }
}