using Microsoft.EntityFrameworkCore;
using Practica3.Infrastructure.Models;

namespace Practica3.Infrastructure.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<UsuarioModel> Usuarios { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UsuarioModel>(entity =>
        {
            entity.HasKey(usuario => usuario.Id);
            entity.Property(usuario => usuario.Nombre).IsRequired().HasMaxLength(100);
            entity.Property(usuario => usuario.Email).IsRequired().HasMaxLength(150);
            entity.HasIndex(usuario => usuario.Email).IsUnique();
        });
    }
}
