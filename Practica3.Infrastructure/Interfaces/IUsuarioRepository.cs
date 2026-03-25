using Practica3.Domain.Entities;
using Practica3.Domain.Repository;

namespace Practica3.Infrastructure.Interfaces;

public interface IUsuarioRepository : IRepository<Usuario>
{
    Task<Usuario?> GetByEmailAsync(string email);
}
