using Microsoft.EntityFrameworkCore;
using SIVI.Models;

namespace SIVI.Data
{
    // Ponte entre as classes e o banco de dados (Entity Framework Core).
    // Cada DbSet vira uma tabela.
    public class SiviContext : DbContext
    {
        public SiviContext(DbContextOptions<SiviContext> options) : base(options)
        {
        }

        // Usuario, Vistoriador e Administrador ficam na mesma tabela "Usuarios".
        // O EF cria uma coluna "Discriminator" para saber o tipo de cada linha.
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Vistoriador> Vistoriadores { get; set; }
        public DbSet<Administrador> Administradores { get; set; }

        public DbSet<Imovel> Imoveis { get; set; }
        public DbSet<Ambiente> Ambientes { get; set; }
        public DbSet<TipoItem> TiposItem { get; set; }
        public DbSet<Contrato> Contratos { get; set; }
        public DbSet<Vistoria> Vistorias { get; set; }
        public DbSet<ItemVistoria> ItensVistoria { get; set; }
        public DbSet<Comparacao> Comparacoes { get; set; }
        public DbSet<Divergencia> Divergencias { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // O SQL Server não aceita dois caminhos de exclusão em cascata até a mesma tabela.
            // Sem isto, apagar um imóvel apagaria os itens por dois lados
            // (Imovel > Ambiente > Item e Imovel > Contrato > Vistoria > Item).
            // Com Restrict, o imóvel só pode ser apagado se não tiver contrato.
            modelBuilder.Entity<Contrato>()
                .HasOne(c => c.Imovel)
                .WithMany()
                .HasForeignKey(c => c.ImovelId)
                .OnDelete(DeleteBehavior.Restrict);

            // Se um usuário for excluído, as vistorias e os laudos dele continuam,
            // só ficam sem o nome de quem fez.
            modelBuilder.Entity<Vistoria>()
                .HasOne(v => v.Vistoriador)
                .WithMany()
                .HasForeignKey(v => v.VistoriadorId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Comparacao>()
                .HasOne(c => c.Administrador)
                .WithMany()
                .HasForeignKey(c => c.AdministradorId)
                .OnDelete(DeleteBehavior.SetNull);

            // Um contrato tem no máximo uma comparação.
            modelBuilder.Entity<Comparacao>()
                .HasOne(c => c.Contrato)
                .WithOne(c => c.Comparacao)
                .HasForeignKey<Comparacao>(c => c.ContratoId);
        }
    }
}
