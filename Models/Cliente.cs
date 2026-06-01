using System.ComponentModel.DataAnnotations;

namespace ClientesCrudWeb.Models;

public class Cliente
{
    public int Id { get; set; }

    [Required(ErrorMessage = "La cédula es obligatoria")]
    [StringLength(20, ErrorMessage = "La cédula no debe superar 20 caracteres")]
    public string Cedula { get; set; } = string.Empty;

    [Required(ErrorMessage = "Los nombres son obligatorios")]
    [StringLength(100, ErrorMessage = "Los nombres no deben superar 100 caracteres")]
    public string Nombres { get; set; } = string.Empty;

    [Required(ErrorMessage = "Los apellidos son obligatorios")]
    [StringLength(100, ErrorMessage = "Los apellidos no deben superar 100 caracteres")]
    public string Apellidos { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo es obligatorio")]
    [EmailAddress(ErrorMessage = "Ingrese un correo válido")]
    [StringLength(120, ErrorMessage = "El correo no debe superar 120 caracteres")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "El teléfono es obligatorio")]
    [StringLength(20, ErrorMessage = "El teléfono no debe superar 20 caracteres")]
    public string Telefono { get; set; } = string.Empty;

    [Required(ErrorMessage = "La dirección es obligatoria")]
    [StringLength(200, ErrorMessage = "La dirección no debe superar 200 caracteres")]
    public string Direccion { get; set; } = string.Empty;

    [Required(ErrorMessage = "La ciudad es obligatoria")]
    [StringLength(80, ErrorMessage = "La ciudad no debe superar 80 caracteres")]
    public string Ciudad { get; set; } = string.Empty;

    [Required(ErrorMessage = "La provincia es obligatoria")]
    [StringLength(80, ErrorMessage = "La provincia no debe superar 80 caracteres")]
    public string Provincia { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha de nacimiento es obligatoria")]
    [DataType(DataType.Date)]
    public DateTime FechaNacimiento { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "El género es obligatorio")]
    [StringLength(20, ErrorMessage = "El género no debe superar 20 caracteres")]
    public string Genero { get; set; } = string.Empty;

    [Required(ErrorMessage = "El estado es obligatorio")]
    public bool Estado { get; set; } = true;

    public DateTime FechaRegistro { get; set; } = DateTime.Now;
}
