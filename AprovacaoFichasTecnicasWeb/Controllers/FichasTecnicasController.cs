using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AprovacaoFichasTecnicasWeb.Data;
using AprovacaoFichasTecnicasWeb.Models;
using AprovacaoFichasTecnicasWeb.Services;

namespace AprovacaoFichasTecnicasWeb.Controllers
{
    public class FichasTecnicasController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IFichaTecnicaSyncService _syncService;
        private readonly IUserService _userService;

        // Construtor com injeção de dependências
        public FichasTecnicasController(AppDbContext context, IFichaTecnicaSyncService syncService, IUserService userService)
        {
            _context = context;
            _syncService = syncService;
            _userService = userService;
        }

        // GET: FichasTecnicas/Index
        public async Task<IActionResult> Index()
        {
            // 1. Executa a sincronização: vai buscar ao Primavera o que está no estado 1 e passa para a Web no estado 0
            await _syncService.ImportarFichasPendentesAsync();

            // 2. Vai buscar à base de dados Web todas as fichas no Estado 0 (Aguarda aprovação)
            var fichasPendentes = await _context.FichasTecnicasWeb
                .Where(f => f.EstadoWeb == 0)
                .OrderByDescending(f => f.DataImportacao)
                .ToListAsync();

            // 3. Envia a lista para a View
            return View(fichasPendentes);
        }

        // GET: FichasTecnicas/Analisar/5
        public async Task<IActionResult> Analisar(int id)
        {
            // 1. Vai buscar os dados do Cabeçalho (Ficha)
            var ficha = await _context.FichasTecnicasWeb.FindAsync(id);
            if (ficha == null)
            {
                return NotFound("Ficha Técnica não encontrada.");
            }

            // 2. Vai buscar as Linhas associadas a esta Ficha
            var linhas = await _context.LinhasAprovacaoWeb
                .Where(l => l.FichaTecnicaWebId == id)
                .OrderBy(l => l.Operacao) 
                .ToListAsync();

            // 3. Enviamos o Cabeçalho pelo ViewBag e as Linhas como Model para a tabela
            ViewBag.Ficha = ficha;

            return View(linhas);
        }

        // POST: FichasTecnicas/GravarAnalise
        [HttpPost]
        public async Task<IActionResult> GravarAnalise(int FichaId, string NotasGerais, List<LinhaAvaliacaoDto> linhas)
        {
            var ficha = await _context.FichasTecnicasWeb.FindAsync(FichaId);
            if (ficha == null) return NotFound();

            // 1. Validação Obrigatória: Se alguma linha for rejeitada (Estado 2), tem de ter justificação
            foreach (var l in linhas)
            {
                if (l.Decisao == 2 && string.IsNullOrWhiteSpace(l.Justificacao))
                {
                    // Como não tem justificação, voltamos à página com uma mensagem de erro
                    TempData["Erro"] = "Todas as linhas rejeitadas necessitam de justificação obrigatória!";
                    return RedirectToAction("Analisar", new { id = FichaId });
                }
            }

            // 2. Gravar as linhas
            string utilizador = _userService.ObterUtilizadorAtual();
            bool temRejeicao = false;

            foreach (var l in linhas)
            {
                var linhaDb = await _context.LinhasAprovacaoWeb.FindAsync(l.LinhaId);
                if (linhaDb != null)
                {
                    linhaDb.EstadoAprovacao = l.Decisao;
                    linhaDb.JustificacaoRejeicao = l.Justificacao ?? string.Empty;
                    linhaDb.UtilizadorAprovacao = utilizador;
                    linhaDb.DataHoraAprovacao = DateTime.Now;

                    if (l.Decisao == 2)
                    {
                        temRejeicao = true;
                    }
                }
            }

            // 3. Atualizar Estado do Cabeçalho Web e Primavera
            ficha.NotasGerais = NotasGerais ?? string.Empty;

            // Simulação de ida ao Primavera atualizar o estado
            var artigoPrimavera = await _context.ArtigosPrimavera.FirstOrDefaultAsync(a => a.Artigo == ficha.ArtigoPrincipal);

            if (temRejeicao)
            {
                // Se alguma linha foi rejeitada
                ficha.EstadoWeb = 2; // Web: Rejeitada
                if (artigoPrimavera != null) artigoPrimavera.EstadoPrimavera = 3; // Primavera: Rejeitada
            }
            else
            {
                // Se todas as linhas foram aprovadas
                ficha.EstadoWeb = 1; // Web: Aprovada
                if (artigoPrimavera != null) artigoPrimavera.EstadoPrimavera = 4; // Primavera: Aprovado
            }

            // 4. Guardar na base de dados
            await _context.SaveChangesAsync();

            // 5. Mostrar mensagem de sucesso e voltar ao menu principal
            TempData["Sucesso"] = "A avaliação da Ficha Técnica foi guardada com sucesso.";
            return RedirectToAction("Index");
        }

        // GET: FichasTecnicas/Reavaliacao
        public async Task<IActionResult> Reavaliacao()
        {
            // 1. Executa a sincronização: Web=2 + Primavera=2 → Web=3 com linhas actualizadas
            await _syncService.SincronizarReavaliacaoAsync();

            // 2. Vai buscar todas as fichas em Estado 3 (Reavaliação)
            var fichasReavaliacao = await _context.FichasTecnicasWeb
                .Where(f => f.EstadoWeb == 3)
                .OrderByDescending(f => f.DataImportacao)
                .ToListAsync();

            return View(fichasReavaliacao);
        }

        // GET: FichasTecnicas/AnalisarReavaliacao/5
        // Reutiliza exatamente a mesma lógica do Analisar, mas com contexto diferente
        public async Task<IActionResult> AnalisarReavaliacao(int id)
        {
            var ficha = await _context.FichasTecnicasWeb.FindAsync(id);
            if (ficha == null) return NotFound("Ficha Técnica não encontrada.");

            // Validar que é mesmo uma ficha de Reavaliação (Estado 3)
            if (ficha.EstadoWeb != 3)
                return RedirectToAction("Reavaliacao");

            var linhas = await _context.LinhasAprovacaoWeb
                .Where(l => l.FichaTecnicaWebId == id)
                .OrderBy(l => l.Operacao)
                .ToListAsync();

            ViewBag.Ficha = ficha;
            ViewBag.ModoReavaliacao = true; // Sinaliza à View que é Reavaliação

            return View("Analisar", linhas); // Reutiliza a mesma View do Analisar!
        }

        // POST: FichasTecnicas/GravarReavaliacao
        [HttpPost]
        public async Task<IActionResult> GravarReavaliacao(int FichaId, string NotasGerais, List<LinhaAvaliacaoDto> linhas)
        {
            var ficha = await _context.FichasTecnicasWeb.FindAsync(FichaId);
            if (ficha == null) return NotFound();

            // 1. Validação: rejeições precisam de justificação
            foreach (var l in linhas)
            {
                if (l.Decisao == 2 && string.IsNullOrWhiteSpace(l.Justificacao))
                {
                    TempData["Erro"] = "Todas as linhas rejeitadas necessitam de justificação obrigatória!";
                    return RedirectToAction("AnalisarReavaliacao", new { id = FichaId });
                }
            }

            // 2. Gravar as linhas
            string utilizador = _userService.ObterUtilizadorAtual();
            bool temRejeicao = false;

            foreach (var l in linhas)
            {
                var linhaDb = await _context.LinhasAprovacaoWeb.FindAsync(l.LinhaId);
                if (linhaDb != null)
                {
                    linhaDb.EstadoAprovacao = l.Decisao;
                    linhaDb.JustificacaoRejeicao = l.Justificacao ?? string.Empty;
                    linhaDb.UtilizadorAprovacao = utilizador;
                    linhaDb.DataHoraAprovacao = DateTime.Now;

                    if (l.Decisao == 2) temRejeicao = true;
                }
            }

            // 3. Máquina de estados (igual ao fluxo de Aprovação)
            ficha.NotasGerais = NotasGerais ?? string.Empty;
            var artigoPrimavera = await _context.ArtigosPrimavera
                .FirstOrDefaultAsync(a => a.Artigo == ficha.ArtigoPrincipal);

            if (temRejeicao)
            {
                ficha.EstadoWeb = 2;                                      // Web: Rejeitada novamente
                if (artigoPrimavera != null) artigoPrimavera.EstadoPrimavera = 3; // Primavera: Rejeitada
            }
            else
            {
                ficha.EstadoWeb = 1;                                      // Web: Aprovada
                if (artigoPrimavera != null) artigoPrimavera.EstadoPrimavera = 4; // Primavera: Aprovado
            }

            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "A reavaliação da Ficha Técnica foi guardada com sucesso.";
            return RedirectToAction("Reavaliacao");
        }


        // ─── ADICIONAR ao FichasTecnicasController.cs ────────────────────────────────
        // Cola estas duas ações dentro da classe FichasTecnicasController, a seguir ao GravarReavaliacao

        // GET: FichasTecnicas/Historico
        public async Task<IActionResult> Historico()
        {
            // Carrega apenas fichas no Estado 1 (Aprovadas)
            var fichasAprovadas = await _context.FichasTecnicasWeb
                .Where(f => f.EstadoWeb == 1)
                .OrderByDescending(f => f.DataImportacao)
                .ToListAsync();

            return View(fichasAprovadas);
        }

        // GET: FichasTecnicas/DetalheHistorico/5
        public async Task<IActionResult> DetalheHistorico(int id)
        {
            // Carrega a ficha com todas as suas linhas
            var ficha = await _context.FichasTecnicasWeb
                .Include(f => f.Linhas)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (ficha == null)
                return NotFound("Ficha Técnica não encontrada.");

            // Só permite ver o histórico de fichas aprovadas
            if (ficha.EstadoWeb != 1)
            {
                TempData["Aviso"] = "Só é possível visualizar o histórico de fichas aprovadas.";
                return RedirectToAction("Historico");
            }

            return View(ficha);
        }
    }
}