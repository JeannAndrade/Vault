using Domain.Corretoras;
using Domain.Cotacoes;
using Domain.Emissores;
using Domain.Objetivos;
using Domain.Produtos;
using Domain.TiposRenda;
using LumiaFoundation.Core.Domain;
using LumiaFoundation.EFRepository.Repository;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Context;

public class VaultDbContext(DbContextOptions<VaultDbContext> options) : RepositoryContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(VaultDbContext).Assembly,
            type => type != typeof(RoleConfiguration));

        // Depois delas, para alcançar todas as entidades já registradas
        foreach (var tipo in modelBuilder.Model.GetEntityTypes()
                     .Where(t => typeof(Entity).IsAssignableFrom(t.ClrType)))
        {
            modelBuilder.Entity(tipo.ClrType)
                .Property(nameof(Entity.Id))
                .ValueGeneratedNever();
        }

        base.OnModelCreating(modelBuilder);
    }

    public DbSet<Corretora> Corretoras => Set<Corretora>();
    public DbSet<Cotacao> Cotacoes => Set<Cotacao>();
    public DbSet<Emissor> Emissores => Set<Emissor>();
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<Objetivo> Objetivos => Set<Objetivo>();
    public DbSet<TipoRenda> TiposRenda => Set<TipoRenda>();
}
