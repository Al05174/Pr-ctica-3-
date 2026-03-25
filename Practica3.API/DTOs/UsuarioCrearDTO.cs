using System.ComponentModel.DataAnnotations;

namespace Practica3.API.DTOs;

public class UsuarioCrearDTO
{
    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;
}
