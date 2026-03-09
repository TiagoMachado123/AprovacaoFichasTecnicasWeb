using AprovacaoFichasTecnicasWeb.Models;
using Microsoft.EntityFrameworkCore;
namespace AprovacaoFichasTecnicasWeb.Data 
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Estas propriedades DbSet vão transformar-se nas tuas tabelas no SQL Server
        public DbSet<FichaTecnicaWeb> FichasTecnicasWeb { get; set; }
        public DbSet<LinhaAprovacaoWeb> LinhasAprovacaoWeb { get; set; }
        public DbSet<Utilizador> Utilizadores { get; set; }

        // As tabelas falsas do Primavera
        public DbSet<ArtigoPrimavera> ArtigosPrimavera { get; set; }
        public DbSet<GprArtigoOperacao> GprArtigoOperacoes { get; set; }
        public DbSet<GprArtigoComponente> GprArtigoComponentes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Artigos
            modelBuilder.Entity<ArtigoPrimavera>().HasData(
                new ArtigoPrimavera { Artigo = "MESA-001", Descricao = "Mesa de Jantar Carvalho", CodBarras = "123456789", UnidadeBase = "UN", EstadoPrimavera = 1 },
                new ArtigoPrimavera { Artigo = "TAB-CARV", Descricao = "Tábua de Carvalho 2m", CodBarras = "987654321", UnidadeBase = "UN", EstadoPrimavera = 0 },
                new ArtigoPrimavera { Artigo = "PERNA-MET", Descricao = "Perna Metálica Preta", CodBarras = "111222333", UnidadeBase = "UN", EstadoPrimavera = 0 },
                new ArtigoPrimavera { Artigo = "PARAF-8MM", Descricao = "Parafuso 8mm", CodBarras = "444555666", UnidadeBase = "CX", EstadoPrimavera = 0 },
                new ArtigoPrimavera { Artigo = "VERNIZ-IN", Descricao = "Verniz Incolor", CodBarras = "777888999", UnidadeBase = "LT", EstadoPrimavera = 0 }
            );

            // Gerar IDs fixos para podermos relacionar as tabelas
            var idOpCorte = Guid.Parse("11111111-1111-1111-1111-111111111111");
            var idOpMontagem = Guid.Parse("22222222-2222-2222-2222-222222222222");

            // 2. Operações
            modelBuilder.Entity<GprArtigoOperacao>().HasData(
                new GprArtigoOperacao { IDOperacao = idOpCorte, Artigo = "MESA-001", Alternativa = "Principal", Operacao = "OP01", OperacaoProducao = "Corte", Descricao = "Cortar e envernizar o tampo", TempoOperacao = 1.5m },
                new GprArtigoOperacao { IDOperacao = idOpMontagem, Artigo = "MESA-001", Alternativa = "Principal", Operacao = "OP02", OperacaoProducao = "Montagem", Descricao = "Aparafusar pernas ao tampo", TempoOperacao = 0.5m }
            );

            // 3. Componentes
            modelBuilder.Entity<GprArtigoComponente>().HasData(
                new GprArtigoComponente { IDComponente = Guid.NewGuid(), Artigo = "MESA-001", IDOperacao = idOpCorte, Componente = "TAB-CARV", Consumo = 1.0m, ConsumoPor = 1.0m },
                new GprArtigoComponente { IDComponente = Guid.NewGuid(), Artigo = "MESA-001", IDOperacao = idOpCorte, Componente = "VERNIZ-IN", Consumo = 0.5m, ConsumoPor = 1.0m },
                new GprArtigoComponente { IDComponente = Guid.NewGuid(), Artigo = "MESA-001", IDOperacao = idOpMontagem, Componente = "PERNA-MET", Consumo = 4.0m, ConsumoPor = 1.0m },
                new GprArtigoComponente { IDComponente = Guid.NewGuid(), Artigo = "MESA-001", IDOperacao = idOpMontagem, Componente = "PARAF-8MM", Consumo = 0.2m, ConsumoPor = 1.0m }
            );
        }
    }
}