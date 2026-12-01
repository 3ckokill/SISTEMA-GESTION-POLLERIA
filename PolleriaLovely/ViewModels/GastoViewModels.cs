using System.ComponentModel.DataAnnotations;
using PolleriaLovely.Models;

namespace PolleriaLovely.ViewModels
{
    public class GastoEdicionViewModel
    {
        public int IdGasto { get; set; }

        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [StringLength(200, ErrorMessage = "La descripción no puede superar los 200 caracteres.")]
        [RegularExpression(ReglasNegocio.PatronDescripcionConLetras, ErrorMessage = "La descripción debe contener al menos una palabra.")]
        public string Descripcion { get; set; } = string.Empty;

        [Range(1, 6, ErrorMessage = "Debe seleccionar una categoría válida.")]
        public CategoriaGasto Categoria { get; set; }

        [Range(typeof(decimal), "0.50", "10000.00", ErrorMessage = "El monto debe estar entre S/ 0.50 y S/ 10,000.00.")]
        [RegularExpression(@"^\d+([.,]\d{1,2})?$", ErrorMessage = "El monto no puede tener más de 2 decimales.")]
        public decimal Monto { get; set; }

        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; } = DateTime.Today;

        [Range(0, 4, ErrorMessage = "Debe seleccionar un método de pago válido.")]
        public MetodoPago MetodoPago { get; set; }

        [StringLength(500, ErrorMessage = "Las observaciones no pueden superar los 500 caracteres.")]
        [RegularExpression(ReglasNegocio.PatronTextoConPalabra, ErrorMessage = "Las observaciones deben contener al menos una palabra.")]
        public string? Observaciones { get; set; }
    }

    public class GastoListadoViewModel
    {
        public int IdGasto { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public CategoriaGasto Categoria { get; set; }
        public decimal Monto { get; set; }
        public DateTime Fecha { get; set; }
        public MetodoPago MetodoPago { get; set; }
        public string Usuario { get; set; } = string.Empty;
        public bool Anulado { get; set; }
    }
}
