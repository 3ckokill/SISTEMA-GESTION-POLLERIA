using Microsoft.EntityFrameworkCore;
using PolleriaLovely.Data;
using PolleriaLovely.Models;

namespace PolleriaLovely.Services
{
    public class InventarioService
    {
        private readonly BibliotecaDbContext _context;

        public InventarioService(BibliotecaDbContext context)
        {
            _context = context;
        }

        public async Task<ResultadoConsumo> PrepararConsumoAsync(IEnumerable<(int IdProducto, int Cantidad)> lineas)
        {
            var cantidadesPorProducto = lineas
                .GroupBy(linea => linea.IdProducto)
                .ToDictionary(grupo => grupo.Key, grupo => grupo.Sum(linea => linea.Cantidad));

            var productos = await _context.Productos
                .AsNoTracking()
                .Where(p => cantidadesPorProducto.Keys.Contains(p.IdProducto))
                .ToDictionaryAsync(p => p.IdProducto);

            var nombresInsumosFijos = new[]
            {
                ReglasNegocio.InsumoPolloEntero,
                ReglasNegocio.InsumoPapaBlanca,
                ReglasNegocio.InsumoAceiteVegetal,
                ReglasNegocio.InsumoSal
            };

            var insumosFijos = await _context.Insumos
                .Where(i => nombresInsumosFijos.Contains(i.NombreInsumo) && i.Estado)
                .ToDictionaryAsync(i => i.NombreInsumo);

            var consumos = new Dictionary<int, ConsumoInsumo>();

            bool AgregarConsumoFijo(string nombreInsumo, decimal cantidad)
            {
                if (!insumosFijos.TryGetValue(nombreInsumo, out var insumo))
                    return false;

                AgregarConsumo(insumo, cantidad);
                return true;
            }

            foreach (var (idProducto, cantidadProducto) in cantidadesPorProducto)
            {
                if (!productos.TryGetValue(idProducto, out var producto))
                    continue;

                if (!producto.RequiereReceta)
                    continue;

                var factorPollo = ReglasNegocio.FactorRecetaPollo(producto.NombreProducto);
                if (factorPollo.HasValue)
                {
                    var factor = factorPollo.Value;
                    if (!AgregarConsumoFijo(
                            ReglasNegocio.InsumoPolloEntero,
                            factor * cantidadProducto))
                    {
                        return ResultadoConsumo.Invalido(
                            $"No se encuentra el insumo fijo «{ReglasNegocio.InsumoPolloEntero}». Configure ese insumo antes de cobrar.");
                    }

                    var porcionesPapas = factor * ReglasNegocio.PorcionesPapasPorPolloEntero * cantidadProducto;
                    if (!AgregarConsumoFijo(ReglasNegocio.InsumoPapaBlanca, ReglasNegocio.PapaPorPorcionKg * porcionesPapas) ||
                        !AgregarConsumoFijo(ReglasNegocio.InsumoAceiteVegetal, ReglasNegocio.AceitePorPorcionLitros * porcionesPapas) ||
                        !AgregarConsumoFijo(ReglasNegocio.InsumoSal, ReglasNegocio.SalPorPorcionKg * porcionesPapas))
                    {
                        return ResultadoConsumo.Invalido(
                            "No están configurados todos los insumos fijos de las papas (papa, aceite y sal). Configure el inventario antes de cobrar.");
                    }

                    continue;
                }

                if (producto.NombreProducto == ReglasNegocio.ProductoPapasFritas)
                {
                    var porcionesPapas = cantidadProducto;
                    if (!AgregarConsumoFijo(ReglasNegocio.InsumoPapaBlanca, ReglasNegocio.PapaPorPorcionKg * porcionesPapas) ||
                        !AgregarConsumoFijo(ReglasNegocio.InsumoAceiteVegetal, ReglasNegocio.AceitePorPorcionLitros * porcionesPapas) ||
                        !AgregarConsumoFijo(ReglasNegocio.InsumoSal, ReglasNegocio.SalPorPorcionKg * porcionesPapas))
                    {
                        return ResultadoConsumo.Invalido(
                            "No están configurados todos los insumos fijos de las papas (papa, aceite y sal). Configure el inventario antes de cobrar.");
                    }
                }
            }

            var idsProductosConRecetaEditable = cantidadesPorProducto.Keys
                .Where(id => productos.TryGetValue(id, out var producto) &&
                             producto.RequiereReceta &&
                             !ReglasNegocio.EsRecetaFija(producto.NombreProducto))
                .ToList();

            var recetas = await _context.ProductoInsumos
                .Include(pi => pi.Insumo)
                .Where(pi => idsProductosConRecetaEditable.Contains(pi.IdProducto))
                .ToListAsync();

            foreach (var receta in recetas)
            {
                AgregarConsumo(
                    receta.Insumo,
                    receta.Cantidad * cantidadesPorProducto[receta.IdProducto]);
            }

            var faltante = consumos.Values.FirstOrDefault(consumo => consumo.Insumo.Stock < consumo.Cantidad);
            if (faltante != null)
            {
                var disponible = faltante.Insumo.Stock;
                return ResultadoConsumo.Invalido(
                    $"Stock insuficiente de «{faltante.Insumo.NombreInsumo}». Necesitas {faltante.Cantidad:N2} {faltante.Insumo.UnidadMedida} y hay {disponible:N2}.");
            }

            return ResultadoConsumo.Valido(consumos.Values.ToList());

            void AgregarConsumo(Insumo insumo, decimal cantidad)
            {
                if (consumos.TryGetValue(insumo.IdInsumo, out var existente))
                {
                    existente.Cantidad += cantidad;
                }
                else
                {
                    consumos[insumo.IdInsumo] = new ConsumoInsumo
                    {
                        Insumo = insumo,
                        Cantidad = cantidad
                    };
                }
            }
        }

        public void AplicarConsumo(ResultadoConsumo resultado)
        {
            foreach (var consumo in resultado.Consumos)
                consumo.Insumo.Stock -= consumo.Cantidad;
        }
    }

    public class ResultadoConsumo
    {
        public bool EsValido { get; private init; }

        public string? Mensaje { get; private init; }

        public List<ConsumoInsumo> Consumos { get; private init; } = new();

        public static ResultadoConsumo Valido(List<ConsumoInsumo> consumos) =>
            new() { EsValido = true, Consumos = consumos };

        public static ResultadoConsumo Invalido(string mensaje) =>
            new() { EsValido = false, Mensaje = mensaje };
    }

    public class ConsumoInsumo
    {
        public Insumo Insumo { get; init; } = null!;

        public decimal Cantidad { get; set; }
    }
}
