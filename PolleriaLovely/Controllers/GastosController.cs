using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using PolleriaLovely.Data;
using PolleriaLovely.Models;
using PolleriaLovely.ViewModels;

namespace PolleriaLovely.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class GastosController : Controller
    {
        private readonly BibliotecaDbContext _context;

        public GastosController(BibliotecaDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index(DateTime? fechaInicio, DateTime? fechaFinal)
        {
            var hoy = DateTime.Today;
            var limite = hoy.AddYears(-10);

            bool FueraDeRango(DateTime? f) => f.HasValue && (f.Value.Date < limite || f.Value.Date > hoy);

            if (FueraDeRango(fechaInicio) || FueraDeRango(fechaFinal))
            {
                TempData["Error"] = "Las fechas deben estar entre hace 10 años y hoy.";
                fechaInicio = null;
                fechaFinal = null;
            }
            else if (fechaInicio.HasValue && fechaFinal.HasValue
                     && fechaFinal.Value.Date < fechaInicio.Value.Date)
            {
                TempData["Error"] = "La fecha final debe ser igual o posterior a la fecha inicial.";
                fechaInicio = null;
                fechaFinal = null;
            }

            var query = _context.Gastos
                .AsNoTracking()
                .Include(g => g.Usuario)
                .AsQueryable();

            if (fechaInicio.HasValue)
                query = query.Where(g => g.Fecha >= fechaInicio.Value.Date);
            if (fechaFinal.HasValue)
                query = query.Where(g => g.Fecha < fechaFinal.Value.Date.AddDays(1));

            ViewBag.FechaInicio = fechaInicio?.ToString("yyyy-MM-dd");
            ViewBag.FechaFinal = fechaFinal?.ToString("yyyy-MM-dd");

            var gastos = await query
                .OrderByDescending(g => g.Fecha)
                .ThenByDescending(g => g.IdGasto)
                .Select(g => new GastoListadoViewModel
                {
                    IdGasto = g.IdGasto,
                    Descripcion = g.Descripcion,
                    Categoria = g.Categoria,
                    Monto = g.Monto,
                    Fecha = g.Fecha,
                    MetodoPago = g.MetodoPago,
                    Usuario = g.Usuario.NombreUsuario,
                    Anulado = g.Anulado
                })
                .ToListAsync();

            return View(gastos);
        }

        public IActionResult Create() => View(new GastoEdicionViewModel { Fecha = DateTime.Today });

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GastoEdicionViewModel modelo)
        {
            NormalizarErroresEnumerados(modelo);
            ValidarFecha(modelo.Fecha);

            if (ModelState.IsValid)
            {
                var idUsuario = UsuarioActualId();
                if (idUsuario == null) return Forbid();

                _context.Gastos.Add(new Gasto
                {
                    Descripcion = modelo.Descripcion.Trim(),
                    Categoria = modelo.Categoria,
                    Monto = modelo.Monto,
                    Fecha = modelo.Fecha.Date,
                    MetodoPago = modelo.MetodoPago,
                    Observaciones = string.IsNullOrWhiteSpace(modelo.Observaciones) ? null : modelo.Observaciones.Trim(),
                    IdUsuario = idUsuario.Value
                });
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "El gasto se registró correctamente.";
                return RedirectToAction(nameof(Index));
            }

            return View(modelo);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var gasto = await _context.Gastos.AsNoTracking().FirstOrDefaultAsync(g => g.IdGasto == id);
            if (gasto == null || gasto.Anulado) return NotFound();
            return View(ToViewModel(gasto));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(GastoEdicionViewModel modelo)
        {
            var gasto = await _context.Gastos.FirstOrDefaultAsync(g => g.IdGasto == modelo.IdGasto);
            if (gasto == null || gasto.Anulado) return NotFound();

            NormalizarErroresEnumerados(modelo);
            if (modelo.Fecha.Date != gasto.Fecha.Date)
                ValidarFecha(modelo.Fecha);

            if (ModelState.IsValid)
            {
                gasto.Descripcion = modelo.Descripcion.Trim();
                gasto.Categoria = modelo.Categoria;
                gasto.Monto = modelo.Monto;
                gasto.Fecha = modelo.Fecha.Date;
                gasto.MetodoPago = modelo.MetodoPago;
                gasto.Observaciones = string.IsNullOrWhiteSpace(modelo.Observaciones) ? null : modelo.Observaciones.Trim();
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "El gasto se actualizó correctamente.";
                return RedirectToAction(nameof(Index));
            }

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Anular(int id)
        {
            var gasto = await _context.Gastos.FirstOrDefaultAsync(g => g.IdGasto == id);
            if (gasto == null) return NotFound();
            if (gasto.Anulado)
            {
                TempData["Error"] = "El gasto ya está anulado.";
                return RedirectToAction(nameof(Index));
            }

            gasto.Anulado = true;
            await _context.SaveChangesAsync();
            TempData["Mensaje"] = "El gasto se anuló y no se incluirá en la utilidad.";
            return RedirectToAction(nameof(Index));
        }

        private int? UsuarioActualId()
        {
            var valor = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(valor, out var id) ? id : null;
        }

        private static GastoEdicionViewModel ToViewModel(Gasto gasto) => new()
        {
            IdGasto = gasto.IdGasto,
            Descripcion = gasto.Descripcion,
            Categoria = gasto.Categoria,
            Monto = gasto.Monto,
            Fecha = gasto.Fecha,
            MetodoPago = gasto.MetodoPago,
            Observaciones = gasto.Observaciones
        };

        private void ValidarFecha(DateTime fecha)
        {
            var hoy = DateTime.Today;

            if (fecha.Date > hoy)
            {
                ModelState.AddModelError(nameof(GastoEdicionViewModel.Fecha),
                    "La fecha no puede ser futura.");
            }
            else if (fecha.Date < hoy.AddDays(-1))
            {
                ModelState.AddModelError(nameof(GastoEdicionViewModel.Fecha),
                    "Solo se pueden registrar gastos de hoy o del día anterior.");
            }
        }

        private void NormalizarErroresEnumerados(GastoEdicionViewModel modelo)
        {
            NormalizarCategoria(modelo);
            NormalizarMetodoPago(modelo);
        }

        private void NormalizarCategoria(GastoEdicionViewModel modelo)
        {
            const string clave = nameof(GastoEdicionViewModel.Categoria);
            var texto = Request.Form[clave].ToString().Trim();
            ModelState.Remove(clave);
            ModelState.SetModelValue(clave, new ValueProviderResult(texto));

            if (int.TryParse(texto, out var valor) && Enum.IsDefined(typeof(CategoriaGasto), valor))
            {
                modelo.Categoria = (CategoriaGasto)valor;
                ModelState[clave]!.ValidationState = ModelValidationState.Valid;
                return;
            }

            modelo.Categoria = default;
            ModelState.AddModelError(clave, "Debe seleccionar una categoría válida.");
            ModelState[clave]!.ValidationState = ModelValidationState.Invalid;
        }

        private void NormalizarMetodoPago(GastoEdicionViewModel modelo)
        {
            const string clave = nameof(GastoEdicionViewModel.MetodoPago);
            var texto = Request.Form[clave].ToString().Trim();
            ModelState.Remove(clave);
            ModelState.SetModelValue(clave, new ValueProviderResult(texto));

            if (int.TryParse(texto, out var valor) && Enum.IsDefined(typeof(MetodoPago), valor))
            {
                modelo.MetodoPago = (MetodoPago)valor;
                ModelState[clave]!.ValidationState = ModelValidationState.Valid;
                return;
            }

            modelo.MetodoPago = MetodoPago.NoRegistrado;
            ModelState.AddModelError(clave, "Debe seleccionar un método de pago válido.");
            ModelState[clave]!.ValidationState = ModelValidationState.Invalid;
        }
    }
}
