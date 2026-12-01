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
        public const string PatronTelefono9Digitos = @"^\d{9}$";

        // Nombres: solo letras (con tildes, ñ y ü); admite espacios entre palabras.
        public const string PatronSoloLetras =
            @"^ *[A-Za-zÁÉÍÓÚÜÑáéíóúüñ]+(?: +[A-Za-zÁÉÍÓÚÜÑáéíóúüñ]+)* *$";

        // Descripciones: más de 10 caracteres sin contar los espacios al inicio ni al final.
        public const string PatronDescripcion = @"^\s*\S[\s\S]{9,}\S\s*$";

        // Letras (con tildes, ñ, ü), números y espacios. Sin caracteres especiales.
        public const string PatronAlfanumerico =
            @"^ *[A-Za-zÁÉÍÓÚÜÑáéíóúüñ0-9/]+(?: +[A-Za-zÁÉÍÓÚÜÑáéíóúüñ0-9/]+)* *$";

        // Descripciones: más de 10 caracteres sin contar ningún espacio
        public const string PatronDescripcionAlfanumerica =
            @"^(?=(?: *[A-Za-zÁÉÍÓÚÜÑáéíóúüñ0-9]){11})[A-Za-zÁÉÍÓÚÜÑáéíóúüñ0-9 ]+$";

    }
}
