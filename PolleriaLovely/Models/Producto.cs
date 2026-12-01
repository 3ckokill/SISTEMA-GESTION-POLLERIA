using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace PolleriaLovely.Models
{
    public class Producto
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdProducto { get; set; }
        [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre del producto no puede superar los 100 caracteres.")]
        [RegularExpression(ReglasNegocio.PatronAlfanumerico, ErrorMessage = "El nombre del producto debe contener al menos una palabra.")]
        public string NombreProducto { get; set; } = string.Empty;
        [StringLength(200, ErrorMessage = "La descripción no puede superar los 200 caracteres.")]
        [RegularExpression(ReglasNegocio.PatronDescripcionAlfanumerica, ErrorMessage = "La descripción debe contener al menos una palabra.")]
        public string? Descripcion { get; set; }
        [Range(typeof(decimal), "1.00", "1500.00", ErrorMessage = "El precio debe estar entre S/ 1.00 y S/ 1,500.00.")]
        [RegularExpression(@"^\d+([.,]\d{1,2})?$", ErrorMessage = "El monto no puede tener más de 2 decimales.")]
        public decimal Precio { get; set; }

        public bool Estado { get; set; }
        public bool RequiereReceta { get; set; }
        [Required(ErrorMessage = "Debe seleccionar una categoría.")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una categoría válida.")]
        public int IdCategoria { get; set; }
        [ValidateNever]
        public Categoria? Categoria { get; set; }

        public ICollection<DetalleVenta> DetalleVentas { get; set; } = new List<DetalleVenta>();

        public ICollection<DetallePedido> DetallePedidos { get; set; } = new List<DetallePedido>();

        public ICollection<ProductoInsumo> Receta { get; set; } = new List<ProductoInsumo>();
    }
}

