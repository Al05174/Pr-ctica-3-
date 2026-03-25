using Microsoft.AspNetCore.Mvc;
using Practica3.API.DTOs;
using Practica3.Domain.Entities;
using Practica3.Infrastructure.Exceptions;
using Practica3.Infrastructure.Interfaces;

namespace Practica3.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsuarioController : ControllerBase
{
    private readonly IUsuarioRepository _usuarioRepository;

    public UsuarioController(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UsuarioDTO>>> GetUsuarios()
    {
        var usuarios = await _usuarioRepository.GetAllAsync();
        return Ok(usuarios.Select(MapToDto));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UsuarioDTO>> GetUsuarioPorId(int id)
    {
        var usuario = await _usuarioRepository.GetByIdAsync(id);

        if (usuario is null)
        {
            return NotFound();
        }

        return Ok(MapToDto(usuario));
    }

    [HttpPost]
    public async Task<ActionResult<UsuarioDTO>> CrearUsuario(UsuarioCrearDTO usuarioCrearDto)
    {
        var usuario = new Usuario
        {
            Nombre = usuarioCrearDto.Nombre,
            Email = usuarioCrearDto.Email
        };

        try
        {
            var usuarioCreado = await _usuarioRepository.AddAsync(usuario);
            return CreatedAtAction(nameof(GetUsuarioPorId), new { id = usuarioCreado.Id }, MapToDto(usuarioCreado));
        }
        catch (UsuarioException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> EditarUsuario(int id, UsuarioEditarDTO usuarioEditarDto)
    {
        var usuario = new Usuario
        {
            Id = id,
            Nombre = usuarioEditarDto.Nombre,
            Email = usuarioEditarDto.Email
        };

        try
        {
            var usuarioActualizado = await _usuarioRepository.UpdateAsync(id, usuario);

            if (usuarioActualizado is null)
            {
                return NotFound();
            }

            return NoContent();
        }
        catch (UsuarioException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> EliminarUsuario(int id)
    {
        var eliminado = await _usuarioRepository.DeleteAsync(id);

        if (!eliminado)
        {
            return NotFound();
        }

        return NoContent();
    }

    private static UsuarioDTO MapToDto(Usuario usuario)
    {
        return new UsuarioDTO
        {
            Id = usuario.Id,
            Nombre = usuario.Nombre,
            Email = usuario.Email
        };
    }
}
