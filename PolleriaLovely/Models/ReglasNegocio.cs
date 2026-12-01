namespace PolleriaLovely.Models
{
    // limites del negocio
    public static class ReglasNegocio
    {
        public const int MaxCantidadPorLinea = 99;
        public const int MaxLineasPorPedido = 20;
        public const int MaxUnidadesPorPedido = 200;
        public const decimal MaxStockInsumo = 10000m;
        public const decimal MinEntradaStock = 1.00m;
        public const decimal MinCantidadReceta = 0.0001m;
        public const decimal MaxCantidadReceta = 999999.9999m;
        public const decimal MinPrecioProducto = 1.00m;
        public const decimal MaxPrecioProducto = 1500.00m;
        public const string PatronCorreoCom = @"^[^@\s]+@[^@\s]+\.com$";
        public const string PatronTelefono9Digitos = @"^9\d{8}$";

        public const string ProductoPolloEntero = "Pollo a la Brasa Entero";
        public const string ProductoMedioPollo = "Medio Pollo a la Brasa";
        public const string ProductoCuartoPollo = "1/4 de Pollo";
        public const string ProductoOctavoPollo = "1/8 de Pollo";
        public const string ProductoPapasFritas = "Porción de Papas Fritas";

        public const string InsumoPolloEntero = "Pollo Entero";
        public const string InsumoPapaBlanca = "Papa Blanca";
        public const string InsumoAceiteVegetal = "Aceite Vegetal";
        public const string InsumoSal = "Sal";

        // Una porción estándar de papas: aproximadamente 100 g preparadas,
        // considerando el rendimiento de la papa cruda y el consumo operativo.
        public const decimal PapaPorPorcionKg = 0.18m;
        public const decimal AceitePorPorcionLitros = 0.02m;
        public const decimal SalPorPorcionKg = 0.003m;
        public const decimal PorcionesPapasPorPolloEntero = 4m;

        // Nombres: solo letras (con tildes, ñ y ü); admite espacios entre palabras.
        public const string PatronSoloLetras =
            @"^ *[A-Za-zÁÉÍÓÚÜÑáéíóúüñ]+(?: +[A-Za-zÁÉÍÓÚÜÑáéíóúüñ]+)* *$";

        // Descripciones: al menos una palabra de dos o más letras.
        public const string PatronDescripcion = @"^\s*\S[\s\S]{9,}\S\s*$";

        public const string PatronDescripcionConLetras =
            @"^(?=.*[A-Za-zÁÉÍÓÚÜÑáéíóúüñ]{2,})[\s\S]+$";

        // Letras (con tildes, ñ, ü), números y espacios. Sin caracteres especiales.
        public const string PatronAlfanumerico =
            @"^(?=.*[A-Za-zÁÉÍÓÚÜÑáéíóúüñ]{2,})[A-Za-zÁÉÍÓÚÜÑáéíóúüñ0-9/ ]+$";

        // Descripciones: contenido alfanumérico con al menos una palabra.
        public const string PatronDescripcionAlfanumerica =
            @"^(?=.*[A-Za-zÁÉÍÓÚÜÑáéíóúüñ]{2,})[A-Za-zÁÉÍÓÚÜÑáéíóúüñ0-9 ]+$";

        public const string PatronTextoConPalabra =
            @"^(?=.*[A-Za-zÁÉÍÓÚÜÑáéíóúüñ]{2,})[\s\S]+$";

        public const string PatronDireccionConPalabra =
            @"^(?=.*[A-Za-zÁÉÍÓÚÜÑáéíóúüñ]{2,})[A-Za-zÁÉÍÓÚÜÑáéíóúüñ0-9 .,#/\-]+$";

        public static decimal? FactorRecetaPollo(string nombreProducto) => nombreProducto switch
        {
            ProductoPolloEntero => 1m,
            ProductoMedioPollo => 0.5m,
            ProductoCuartoPollo => 0.25m,
            ProductoOctavoPollo => 0.125m,
            _ => null
        };

        public static bool EsRecetaFija(string nombreProducto) =>
            FactorRecetaPollo(nombreProducto).HasValue ||
            nombreProducto == ProductoPapasFritas;

    }
}
