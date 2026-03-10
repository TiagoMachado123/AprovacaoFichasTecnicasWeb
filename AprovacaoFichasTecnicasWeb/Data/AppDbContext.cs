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

            // ─── ARTIGOS ─────────────────────────────────────────────────────────────
            modelBuilder.Entity<ArtigoPrimavera>().HasData(
                // MESA-001 (já existia)
                new ArtigoPrimavera { Artigo = "MESA-001", Descricao = "Mesa de Jantar Carvalho", CodBarras = "123456789", UnidadeBase = "UN", EstadoPrimavera = 1 },
                new ArtigoPrimavera { Artigo = "TAB-CARV", Descricao = "Tábua de Carvalho 2m", CodBarras = "987654321", UnidadeBase = "UN", EstadoPrimavera = 0 },
                new ArtigoPrimavera { Artigo = "PERNA-MET", Descricao = "Perna Metálica Preta", CodBarras = "111222333", UnidadeBase = "UN", EstadoPrimavera = 0 },
                new ArtigoPrimavera { Artigo = "PARAF-8MM", Descricao = "Parafuso 8mm", CodBarras = "444555666", UnidadeBase = "CX", EstadoPrimavera = 0 },
                new ArtigoPrimavera { Artigo = "VERNIZ-IN", Descricao = "Verniz Incolor", CodBarras = "777888999", UnidadeBase = "LT", EstadoPrimavera = 0 },
                // CADEIRA-001 (novo)
                new ArtigoPrimavera { Artigo = "CADEIRA-001", Descricao = "Cadeira de Escritório Ergonómica", CodBarras = "222000001", UnidadeBase = "UN", EstadoPrimavera = 1 },
                new ArtigoPrimavera { Artigo = "TECIDO-AZ", Descricao = "Tecido Azul Respirável", CodBarras = "222000002", UnidadeBase = "MT", EstadoPrimavera = 0 },
                new ArtigoPrimavera { Artigo = "ESPUMA-50", Descricao = "Espuma de Alta Densidade 50mm", CodBarras = "222000003", UnidadeBase = "UN", EstadoPrimavera = 0 },
                new ArtigoPrimavera { Artigo = "ESTRUT-ALU", Descricao = "Estrutura Alumínio Cromado", CodBarras = "222000004", UnidadeBase = "UN", EstadoPrimavera = 0 },
                new ArtigoPrimavera { Artigo = "PARAF-5MM", Descricao = "Parafuso 5mm", CodBarras = "222000005", UnidadeBase = "CX", EstadoPrimavera = 0 },
                // ARMARIO-002 (novo)
                new ArtigoPrimavera { Artigo = "ARMARIO-002", Descricao = "Armário de 3 Portas Branco", CodBarras = "333000001", UnidadeBase = "UN", EstadoPrimavera = 1 },
                new ArtigoPrimavera { Artigo = "PAI-MDF18", Descricao = "Painel MDF 18mm Branco", CodBarras = "333000002", UnidadeBase = "UN", EstadoPrimavera = 0 },
                new ArtigoPrimavera { Artigo = "DOBRAD-IN", Descricao = "Dobradiça Interna 35mm", CodBarras = "333000003", UnidadeBase = "CX", EstadoPrimavera = 0 },
                new ArtigoPrimavera { Artigo = "CALHA-CORR", Descricao = "Calha Corrediça 45cm", CodBarras = "333000004", UnidadeBase = "UN", EstadoPrimavera = 0 },
                new ArtigoPrimavera { Artigo = "PUXADOR-C", Descricao = "Puxador Cromado", CodBarras = "333000005", UnidadeBase = "UN", EstadoPrimavera = 0 }
            );

            // ─── IDs FIXOS ────────────────────────────────────────────────────────────
            // MESA-001
            var idOpCorte = Guid.Parse("11111111-1111-1111-1111-111111111111");
            var idOpMontagem = Guid.Parse("22222222-2222-2222-2222-222222222222");
            // CADEIRA-001
            var idOpEstofagem = Guid.Parse("aaaa0001-0000-0000-0000-000000000001");
            var idOpMontCad = Guid.Parse("aaaa0001-0000-0000-0000-000000000002");
            // ARMARIO-002
            var idOpCorteCNC = Guid.Parse("cccc0001-0000-0000-0000-000000000001");
            var idOpAssemb = Guid.Parse("cccc0001-0000-0000-0000-000000000002");

            // ─── OPERAÇÕES ────────────────────────────────────────────────────────────
            modelBuilder.Entity<GprArtigoOperacao>().HasData(
                // MESA-001 (já existia)
                new GprArtigoOperacao { IDOperacao = idOpCorte, Artigo = "MESA-001", Alternativa = "Principal", Operacao = "OP01", OperacaoProducao = "Corte", Descricao = "Cortar e envernizar o tampo", TempoOperacao = 1.5m },
                new GprArtigoOperacao { IDOperacao = idOpMontagem, Artigo = "MESA-001", Alternativa = "Principal", Operacao = "OP02", OperacaoProducao = "Montagem", Descricao = "Aparafusar pernas ao tampo", TempoOperacao = 0.5m },
                // CADEIRA-001 (novo)
                new GprArtigoOperacao { IDOperacao = idOpEstofagem, Artigo = "CADEIRA-001", Alternativa = "Principal", Operacao = "OP01", OperacaoProducao = "Estofagem", Descricao = "Cortar e coser tecido com espuma", TempoOperacao = 2.0m },
                new GprArtigoOperacao { IDOperacao = idOpMontCad, Artigo = "CADEIRA-001", Alternativa = "Principal", Operacao = "OP02", OperacaoProducao = "Montagem", Descricao = "Montar estrutura e fixar estofamento", TempoOperacao = 1.0m },
                // ARMARIO-002 (novo)
                new GprArtigoOperacao { IDOperacao = idOpCorteCNC, Artigo = "ARMARIO-002", Alternativa = "Principal", Operacao = "OP01", OperacaoProducao = "Corte CNC", Descricao = "Cortar painéis MDF em medida", TempoOperacao = 1.5m },
                new GprArtigoOperacao { IDOperacao = idOpAssemb, Artigo = "ARMARIO-002", Alternativa = "Principal", Operacao = "OP02", OperacaoProducao = "Assemblagem", Descricao = "Montar corpo, portas e acessórios", TempoOperacao = 2.5m }
            );

            // ─── COMPONENTES ─────────────────────────────────────────────────────────
            modelBuilder.Entity<GprArtigoComponente>().HasData(
                // MESA-001 (já existia — IDs fixos obrigatórios!)
                new GprArtigoComponente { IDComponente = Guid.Parse("5e712144-320b-4a2c-b651-9b9adf1d14e5"), Artigo = "MESA-001", IDOperacao = idOpCorte, Componente = "TAB-CARV", Consumo = 1.0m, ConsumoPor = 1.0m },
                new GprArtigoComponente { IDComponente = Guid.Parse("46097fa6-386c-4612-be27-753f373cccd3"), Artigo = "MESA-001", IDOperacao = idOpCorte, Componente = "VERNIZ-IN", Consumo = 0.5m, ConsumoPor = 1.0m },
                new GprArtigoComponente { IDComponente = Guid.Parse("fa4fbda1-a263-4b69-aa48-433486451384"), Artigo = "MESA-001", IDOperacao = idOpMontagem, Componente = "PERNA-MET", Consumo = 4.0m, ConsumoPor = 1.0m },
                new GprArtigoComponente { IDComponente = Guid.Parse("1b044733-5e8b-4f08-92d7-2e7b60e3f5fa"), Artigo = "MESA-001", IDOperacao = idOpMontagem, Componente = "PARAF-8MM", Consumo = 0.2m, ConsumoPor = 1.0m },
                // CADEIRA-001 (novo)
                new GprArtigoComponente { IDComponente = Guid.Parse("bbbb0001-0000-0000-0000-000000000001"), Artigo = "CADEIRA-001", IDOperacao = idOpEstofagem, Componente = "TECIDO-AZ", Consumo = 1.5m, ConsumoPor = 1.0m },
                new GprArtigoComponente { IDComponente = Guid.Parse("bbbb0001-0000-0000-0000-000000000002"), Artigo = "CADEIRA-001", IDOperacao = idOpEstofagem, Componente = "ESPUMA-50", Consumo = 1.0m, ConsumoPor = 1.0m },
                new GprArtigoComponente { IDComponente = Guid.Parse("bbbb0001-0000-0000-0000-000000000003"), Artigo = "CADEIRA-001", IDOperacao = idOpMontCad, Componente = "ESTRUT-ALU", Consumo = 1.0m, ConsumoPor = 1.0m },
                new GprArtigoComponente { IDComponente = Guid.Parse("bbbb0001-0000-0000-0000-000000000004"), Artigo = "CADEIRA-001", IDOperacao = idOpMontCad, Componente = "PARAF-5MM", Consumo = 0.3m, ConsumoPor = 1.0m },
                // ARMARIO-002 (novo)
                new GprArtigoComponente { IDComponente = Guid.Parse("dddd0001-0000-0000-0000-000000000001"), Artigo = "ARMARIO-002", IDOperacao = idOpCorteCNC, Componente = "PAI-MDF18", Consumo = 6.0m, ConsumoPor = 1.0m },
                new GprArtigoComponente { IDComponente = Guid.Parse("dddd0001-0000-0000-0000-000000000002"), Artigo = "ARMARIO-002", IDOperacao = idOpAssemb, Componente = "DOBRAD-IN", Consumo = 0.6m, ConsumoPor = 1.0m },
                new GprArtigoComponente { IDComponente = Guid.Parse("dddd0001-0000-0000-0000-000000000003"), Artigo = "ARMARIO-002", IDOperacao = idOpAssemb, Componente = "CALHA-CORR", Consumo = 3.0m, ConsumoPor = 1.0m },
                new GprArtigoComponente { IDComponente = Guid.Parse("dddd0001-0000-0000-0000-000000000004"), Artigo = "ARMARIO-002", IDOperacao = idOpAssemb, Componente = "PUXADOR-C", Consumo = 3.0m, ConsumoPor = 1.0m }
            );
        }
    }
}