using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AprovacaoFichasTecnicasWeb.Data;

namespace AprovacaoFichasTecnicasWeb.Controllers
{
    public class DevController : Controller
    {
        private readonly AppDbContext _context;
        public DevController(AppDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            ViewBag.Artigos = await _context.ArtigosPrimavera.ToListAsync();
            ViewBag.Fichas = await _context.FichasTecnicasWeb.ToListAsync();
            return View();
        }

        // Apaga tudo das tabelas Web e repõe todos os artigos Primavera a Estado 1
        [HttpPost]
        public async Task<IActionResult> ResetTotal()
        {
            _context.LinhasAprovacaoWeb.RemoveRange(_context.LinhasAprovacaoWeb);
            _context.FichasTecnicasWeb.RemoveRange(_context.FichasTecnicasWeb);

            var artigosPrincipais = new[] { "MESA-001", "CADEIRA-001", "ARMARIO-002" };
            var artigos = await _context.ArtigosPrimavera
                .Where(a => artigosPrincipais.Contains(a.Artigo))
                .ToListAsync();

            foreach (var a in artigos) a.EstadoPrimavera = 1;

            await _context.SaveChangesAsync();
            TempData["Msg"] = "✅ Reset total feito! Todos os produtos voltaram ao Estado 1 do Primavera.";
            return RedirectToAction("Index");
        }

        // Apenas repõe um artigo específico para estado 1 (para testar reavaliação)
        [HttpPost]
        public async Task<IActionResult> ReporParaReavaliacao(string artigo)
        {
            var a = await _context.ArtigosPrimavera.FindAsync(artigo);
            if (a != null) a.EstadoPrimavera = 2; // Simula: técnico corrigiu no Primavera

            var ficha = await _context.FichasTecnicasWeb
                .FirstOrDefaultAsync(f => f.ArtigoPrincipal == artigo && f.EstadoWeb == 2);
            // Mantém EstadoWeb=2, o sync da Reavaliação trata do resto

            await _context.SaveChangesAsync();
            TempData["Msg"] = $"🔄 '{artigo}' colocado em Primavera=2. Abre o menu Reavaliação para sincronizar.";
            return RedirectToAction("Index");
        }
    }
}