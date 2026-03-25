using Microsoft.EntityFrameworkCore;
using Practica3.Domain.Entities;
using Practica3.Infrastructure.Context;
using Practica3.Infrastructure.Core;
using Practica3.Infrastructure.Exceptions;
using Practica3.Infrastructure.Interfaces;
using Practica3.Infrastructure.Models;

namespace Practica3.Infrastructure.Repositories;

public class UsuarioRepository : BaseRepository<Usuario, UsuarioModel>, IUsuarioRepository
{
    public UsuarioRepository(AppDbContext context) : base(context)
    {
    }

    protected override Usuario ToDomain(UsuarioModel model)
    {
        return new Usuario
        {
            Id = model.Id,
            Nombre = model.Nombre,
            Email = model.Email
        };
    }

    protected override UsuarioModel ToModel(Usuario entity)
    {
        return new UsuarioModel
        {
            Id = entity.Id,
            Nombre = entity.Nombre,
            Email = entity.Email
        };
    }

    public async Task<Usuario?> GetByEmailAsync(string email)
    {
        var model = await DbSet.FirstOrDefaultAsync(usuario => usuario.Email == email);
        return model is null ? null : ToDomain(model);
    }

    public override async Task<Usuario> AddAsync(Usuario entity)
    {
        var existeCorreo = await DbSet.AnyAsync(usuario => usuario.Email == entity.Email);

        if (existeCorreo)
        {
            throw new UsuarioException("Ya existe un usuario con ese correo.");
        }

        return await base.AddAsync(entity);
    }

    public override async Task<Usuario?> UpdateAsync(int id, Usuario entity)
    {
        var model = await DbSet.FindAsync(id);

        if (model is null)
        {
            return null;
        }

        var existeCorreo = await DbSet.AnyAsync(usuario => usuario.Email == entity.Email && usuario.Id != id);

        if (existeCorreo)
        {
            throw new UsuarioException("Ya existe un usuario con ese correo.");
        }

        model.Nombre = entity.Nombre;
        model.Email = entity.Email;

        await Context.SaveChangesAsync();
        return ToDomain(model);
    }
}
