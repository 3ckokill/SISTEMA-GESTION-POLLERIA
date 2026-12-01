using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PolleriaLovely.Data;
using PolleriaLovely.Models;
using PolleriaLovely.ViewModels;
using System.Globalization;

namespace PolleriaLovely.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class RecetasController : Controller
    {
        private readonly BibliotecaDbContext _context;

        public RecetasController(BibliotecaDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Editar(int? id)
        {
            if (id == null) return NotFound();

            var producto = await _context.Productos.AsNoTracking().FirstOrDefaultAsync(p => p.IdProducto == id);
            if (producto == null) return NotFound();

            return View(await CrearModelo(producto));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Agregar(AgregarRecetaLineaViewModel modelo)
        {
            var producto = await _context.Productos.FirstOrDefaultAsync(p => p.IdProducto == modelo.IdProducto);
            if (producto == null) return NotFound();

            if (!producto.RequiereReceta)
            {
                TempData["Error"] = "Este producto está marcado como listo para vender y no requiere receta.";
                return RedirectToAction(nameof(Editar), new { id = modelo.IdProducto });
            }

            if (ReglasNegocio.EsRecetaFija(producto.NombreProducto))
            {
                TempData["Error"] = "La receta de este producto es fija y no se puede modificar desde el sistema.";
                return RedirectToAction(nameof(Editar), new { id = modelo.IdProducto });
            }

            var cantidad = ParsearCantidad(modelo.Cantidad);
            var insumo = await _context.Insumos.FirstOrDefaultAsync(i => i.IdInsumo == modelo.IdInsumo && i.Estado);
            if (insumo == null)
                ModelState.AddModelError(nameof(modelo.IdInsumo), "Seleccione un insumo activo.");
            if (cantidad == null || cantidad < ReglasNegocio.MinCantidadReceta)
                ModelState.AddModelError(nameof(modelo.Cantidad), "Ingrese una cantidad de al menos 0.0001.");
            else if (decimal.Round(cantidad.Value, 4) != cantidad.Value)
                ModelState.AddModelError(nameof(modelo.Cantidad), "La cantidad no puede tener más de 4 decimales.");
            else if (cantidad > ReglasNegocio.MaxCantidadReceta)
                ModelState.AddModelError(nameof(modelo.Cantidad), "La cantidad no puede superar 999,999.9999.");

            if (ModelState.IsValid && insumo != null && cantidad.HasValue)
            {
                var existe = await _context.ProductoInsumos
                    .AnyAsync(pi => pi.IdProducto == modelo.IdProducto && pi.IdInsumo == modelo.IdInsumo);
                if (existe)
                {
                    TempData["Error"] = "Ese insumo ya está incluido en la receta. Edite la receta eliminando la línea anterior y vuelva a agregarla.";
                }
                else
                {
                    _context.ProductoInsumos.Add(new ProductoInsumo
                    {
                        IdProducto = modelo.IdProducto,
                        IdInsumo = modelo.IdInsumo,
                        Cantidad = cantidad.Value
                    });
                    await _context.SaveChangesAsync();
                    TempData["Mensaje"] = $"Se agregó «{insumo.NombreInsumo}» a la receta de «{producto.NombreProducto}».";
                }
                return RedirectToAction(nameof(Editar), new { id = modelo.IdProducto });
            }

            TempData["Error"] = string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            return RedirectToAction(nameof(Editar), new { id = modelo.IdProducto });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id, int idProducto)
        {
            var producto = await _context.Productos
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.IdProducto == idProducto);
            if (producto == null) return NotFound();

            if (!producto.RequiereReceta)
            {
                TempData["Error"] = "Este producto está marcado como listo para vender y no requiere receta.";
                return RedirectToAction(nameof(Editar), new { id = idProducto });
            }

            if (ReglasNegocio.EsRecetaFija(producto.NombreProducto))
            {
                TempData["Error"] = "La receta de este producto es fija y no se puede modificar desde el sistema.";
                return RedirectToAction(nameof(Editar), new { id = idProducto });
            }

            var linea = await _context.ProductoInsumos.FirstOrDefaultAsync(pi => pi.IdProductoInsumo == id && pi.IdProducto == idProducto);
            if (linea != null)
            {
                _context.ProductoInsumos.Remove(linea);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "El insumo se retiró de la receta.";
            }
            return RedirectToAction(nameof(Editar), new { id = idProducto });
        }

        private async Task<RecetaProductoViewModel> CrearModelo(Producto producto)
        {
            var esRecetaFija = producto.RequiereReceta && ReglasNegocio.EsRecetaFija(producto.NombreProducto);
            var lineas = esRecetaFija
                ? CrearLineasRecetaFija(producto.NombreProducto)
                : await _context.ProductoInsumos
                    .AsNoTracking()
                    .Where(pi => pi.IdProducto == producto.IdProducto)
                    .Include(pi => pi.Insumo)
                    .OrderBy(pi => pi.Insumo.NombreInsumo)
                    .Select(pi => new RecetaLineaViewModel
                    {
                        IdProductoInsumo = pi.IdProductoInsumo,
                        NombreInsumo = pi.Insumo.NombreInsumo,
                        UnidadMedida = pi.Insumo.UnidadMedida,
                        Cantidad = pi.Cantidad
                    })
                    .ToListAsync();

            var insumos = await _context.Insumos
                .AsNoTracking()
                .Where(i => i.Estado)
                .OrderBy(i => i.NombreInsumo)
                .ToListAsync();

            return new RecetaProductoViewModel
            {
                IdProducto = producto.IdProducto,
                NombreProducto = producto.NombreProducto,
                RequiereReceta = producto.RequiereReceta,
                EsRecetaFija = esRecetaFija,
                Lineas = lineas,
                InsumosDisponibles = insumos.Select(i => new SelectListItem(i.NombreInsumo, i.IdInsumo.ToString())).ToList()
            };
        }

        private static List<RecetaLineaViewModel> CrearLineasRecetaFija(string nombreProducto)
        {
            var lineas = new List<RecetaLineaViewModel>();
            var factorPollo = ReglasNegocio.FactorRecetaPollo(nombreProducto);

            if (factorPollo.HasValue)
            {
                var factor = factorPollo.Value;
                var porcionesPapas = factor * ReglasNegocio.PorcionesPapasPorPolloEntero;
                lineas.Add(new RecetaLineaViewModel
                {
                    NombreInsumo = ReglasNegocio.InsumoPolloEntero,
                    UnidadMedida = "Unidad",
                    Cantidad = factor
                });
                AgregarLineaPapas(lineas, porcionesPapas);
            }
            else if (nombreProducto == ReglasNegocio.ProductoPapasFritas)
            {
                AgregarLineaPapas(lineas, 1m);
            }

            return lineas;
        }

        private static void AgregarLineaPapas(List<RecetaLineaViewModel> lineas, decimal porciones)
        {
            lineas.Add(new RecetaLineaViewModel
            {
                NombreInsumo = ReglasNegocio.InsumoPapaBlanca,
                UnidadMedida = "kg",
                Cantidad = ReglasNegocio.PapaPorPorcionKg * porciones
            });
            lineas.Add(new RecetaLineaViewModel
            {
                NombreInsumo = ReglasNegocio.InsumoAceiteVegetal,
                UnidadMedida = "L",
                Cantidad = ReglasNegocio.AceitePorPorcionLitros * porciones
            });
            lineas.Add(new RecetaLineaViewModel
            {
                NombreInsumo = ReglasNegocio.InsumoSal,
                UnidadMedida = "kg",
                Cantidad = ReglasNegocio.SalPorPorcionKg * porciones
            });
        }

        private static decimal? ParsearCantidad(string? texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return null;
            var valor = texto.Trim().Replace(" ", "");
            var coma = valor.LastIndexOf(',');
            var punto = valor.LastIndexOf('.');
            if (coma >= 0 && punto >= 0)
                valor = coma > punto ? valor.Replace(".", "").Replace(',', '.') : valor.Replace(",", "");
            else if (coma >= 0)
                valor = valor.Replace(',', '.');
            return decimal.TryParse(valor, NumberStyles.Number, CultureInfo.InvariantCulture, out var cantidad)
                ? cantidad
                : null;
        }
    }
}
