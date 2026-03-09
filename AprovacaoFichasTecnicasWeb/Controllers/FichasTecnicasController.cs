using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AprovacaoFichasTecnicasWeb.Data;
using AprovacaoFichasTecnicasWeb.Services;

namespace AprovacaoFichasTecnicasWeb.Controllers
{
    public class FichasTecnicasController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IFichaTecnicaSyncService _syncService;

        public FichasTecnicasController(AppDbContext context, IFichaTecnicaSyncService syncService)
        {
            _context = context;
            _syncService = syncService;
        }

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
    }
}