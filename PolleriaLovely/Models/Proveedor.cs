using PolleriaLovely.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PolleriaLovely;

public class Proveedor
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int IdProveedor { get; set; }
    [Required(ErrorMessage = "El nombre del proveedor es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre del proveedor no puede superar los 100 caracteres.")]
    [RegularExpression(ReglasNegocio.PatronSoloLetras, ErrorMessage = "El nombre del proveedor solo puede contener letras.")]
    public string NombreProveedor { get; set; } = string.Empty;
    [Required(ErrorMessage = "El RUC es obligatorio.")]
    [StringLength(11, ErrorMessage = "El RUC no puede superar los 11 caracteres.")]
    [RegularExpression(@"^(10|20)\d{9}$", ErrorMessage = "El RUC debe tener 11 dígitos y empezar con 10 o 20.")]
    public string RucProveedor { get; set; } = string.Empty;
    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [StringLength(9, ErrorMessage = "El teléfono no puede superar los 9 dígitos.")]
    [RegularExpression(ReglasNegocio.PatronTelefono9Digitos, ErrorMessage = "El teléfono debe tener exactamente 9 dígitos y empezar con 9.")]
    public string Telefono { get; set; } = string.Empty;
    [Required(ErrorMessage = "La dirección es obligatoria.")]
    [StringLength(200, ErrorMessage = "La dirección no puede superar los 200 caracteres.")]
    [RegularExpression(ReglasNegocio.PatronDireccionConPalabra, ErrorMessage = "La dirección debe contener al menos una palabra y solo puede usar letras, números y separadores habituales.")]
    public string Direccion { get; set; } = string.Empty;

    public bool Estado { get; set; }

    public ICollection<Insumo> Insumos { get; set; } = new List<Insumo>();

}
