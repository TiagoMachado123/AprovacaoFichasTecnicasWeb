using Microsoft.EntityFrameworkCore;
using AprovacaoFichasTecnicasWeb.Models;
using AprovacaoFichasTecnicasWeb.Data;

namespace AprovacaoFichasTecnicasWeb.Services
{
    public interface IFichaTecnicaSyncService
    {
        Task ImportarFichasPendentesAsync();
    }

    public class FichaTecnicaSyncService : IFichaTecnicaSyncService
    {
        private readonly AppDbContext _context;

        public FichaTecnicaSyncService(AppDbContext context)
        {
            _context = context;
        }

        public async Task ImportarFichasPendentesAsync()
        {
            var artigosParaImportar = await _context.ArtigosPrimavera
                .Where(a => a.EstadoPrimavera == 1 &&
                            !_context.FichasTecnicasWeb.Any(f => f.ArtigoPrincipal == a.Artigo))
                .ToListAsync();

            foreach (var artigo in artigosParaImportar)
            {
                var novaFichaWeb = new FichaTecnicaWeb
                {
                    ArtigoPrincipal = artigo.Artigo,
                    DescricaoArtigo = artigo.Descricao,
                    Alternativa = "Principal",
                    EstadoWeb = 0,
                    NotasGerais = string.Empty,
                    DataImportacao = DateTime.Now
                };

                _context.FichasTecnicasWeb.Add(novaFichaWeb);
                await _context.SaveChangesAsync();

                var linhasPrimavera = await (
                    from op in _context.GprArtigoOperacoes
                    join comp in _context.GprArtigoComponentes
                        on new { op.Artigo, op.IDOperacao } equals new { comp.Artigo, comp.IDOperacao }
                    join artComp in _context.ArtigosPrimavera
                        on comp.Componente equals artComp.Artigo
                    where op.Artigo == artigo.Artigo
                    select new LinhaAprovacaoWeb
                    {
                        FichaTecnicaWebId = novaFichaWeb.Id,
                        Operacao = $"{op.Operacao} - {op.Descricao}",
                        Componente = comp.Componente,
                        DescricaoComponente = artComp.Descricao,
                        Quantidade = (double)comp.Consumo,
                        Unidade = artComp.UnidadeBase,
                        EstadoAprovacao = 0,
                        JustificacaoRejeicao = string.Empty,
                        UtilizadorAprovacao = string.Empty
                    }).ToListAsync();

                _context.LinhasAprovacaoWeb.AddRange(linhasPrimavera);
            }

            await _context.SaveChangesAsync();
        }
    }
}
