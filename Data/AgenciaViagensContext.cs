using Microsoft.EntityFrameworkCore;
using AgenciaViagensApp.Models;

namespace AgenciaViagensApp.Data
{
    public class AgenciaViagensContext : DbContext
    {
        public AgenciaViagensContext(DbContextOptions<AgenciaViagensContext> options) : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Viagem> Viagens { get; set; }
        public DbSet<Transporte> Transportes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurações para Cliente
            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nome).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(150);
                entity.Property(e => e.Telefone).IsRequired().HasMaxLength(20);
                entity.Property(e => e.CPF).IsRequired().HasMaxLength(14);
                entity.Property(e => e.Endereco).HasMaxLength(200);
                entity.Property(e => e.Cidade).HasMaxLength(50);
                entity.Property(e => e.Estado).HasMaxLength(2);
                entity.Property(e => e.CEP).HasMaxLength(10);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.CPF).IsUnique();
            });

            // Configurações para Transporte
            modelBuilder.Entity<Transporte>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nome).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Empresa).HasMaxLength(100);
                entity.Property(e => e.Modelo).HasMaxLength(50);
                entity.Property(e => e.Descricao).HasMaxLength(500);
                entity.Property(e => e.PrecoPorKm).HasColumnType("decimal(18,2)");
            });

            // Configurações para Viagem
            modelBuilder.Entity<Viagem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Destino).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Origem).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Observacoes).HasMaxLength(500);
                entity.Property(e => e.PrecoTotal).HasColumnType("decimal(18,2)");

                // Relacionamentos
                entity.HasOne(v => v.Cliente)
                      .WithMany(c => c.Viagens)
                      .HasForeignKey(v => v.ClienteId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(v => v.Transporte)
                      .WithMany(t => t.Viagens)
                      .HasForeignKey(v => v.TransporteId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Dados iniciais para Transportes
            modelBuilder.Entity<Transporte>().HasData(
                new Transporte
                {
                    Id = 1,
                    Nome = "Avião Comercial",
                    Tipo = TipoTransporte.Aviao,
                    Empresa = "Companhia Aérea Nacional",
                    Modelo = "Boeing 737",
                    Capacidade = 180,
                    PrecoPorKm = 0.50m,
                    Descricao = "Voo comercial com serviço completo",
                    Ativo = true,
                    DataCadastro = new DateTime(2024, 1, 1)
                },
                new Transporte
                {
                    Id = 2,
                    Nome = "Ônibus Executivo",
                    Tipo = TipoTransporte.Onibus,
                    Empresa = "Viação Turismo",
                    Modelo = "Mercedes-Benz O500",
                    Capacidade = 45,
                    PrecoPorKm = 0.15m,
                    Descricao = "Ônibus executivo com ar condicionado e poltronas reclináveis",
                    Ativo = true,
                    DataCadastro = new DateTime(2024, 1, 1)
                },
                new Transporte
                {
                    Id = 3,
                    Nome = "Van de Turismo",
                    Tipo = TipoTransporte.Carro,
                    Empresa = "Turismo Express",
                    Modelo = "Sprinter",
                    Capacidade = 15,
                    PrecoPorKm = 0.25m,
                    Descricao = "Van confortável para grupos pequenos",
                    Ativo = true,
                    DataCadastro = new DateTime(2024, 1, 1)
                }
            );
        }
    }
}

