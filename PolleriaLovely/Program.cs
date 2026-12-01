using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PolleriaLovely.Data;
using PolleriaLovely.Models;
using PolleriaLovely.Services;
using QuestPDF.Infrastructure;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

QuestPDF.Settings.License = LicenseType.Community;

builder.Services.AddControllersWithViews(options =>
{
    var m = options.ModelBindingMessageProvider;
    m.SetValueIsInvalidAccessor(v => $"El valor '{v}' no es válido.");
    m.SetAttemptedValueIsInvalidAccessor((v, campo) => $"El valor '{v}' no es válido para {campo}.");
    m.SetValueMustBeANumberAccessor(campo => $"El campo {campo} debe ser un número.");
    m.SetValueMustNotBeNullAccessor(v => "Este campo es obligatorio.");
    m.SetMissingBindRequiredValueAccessor(campo => $"Debe indicar un valor para {campo}.");
    m.SetMissingKeyOrValueAccessor(() => "Debe ingresar un valor.");
    m.SetMissingRequestBodyRequiredValueAccessor(() => "Se requiere el contenido de la solicitud.");
    m.SetUnknownValueIsInvalidAccessor(campo => $"El valor ingresado no es válido para {campo}.");
    m.SetNonPropertyAttemptedValueIsInvalidAccessor(v => $"El valor '{v}' no es válido.");
    m.SetNonPropertyUnknownValueIsInvalidAccessor(() => "El valor ingresado no es válido.");
    m.SetNonPropertyValueMustBeANumberAccessor(() => "El campo debe ser un número.");
});
builder.Services.AddSignalR();

builder.Services.AddDbContext<BibliotecaDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("ThirdDefaultConnection")));

builder.Services.AddScoped<IPasswordHasher<Usuario>,
    PasswordHasher<Usuario>>();
builder.Services.AddScoped<InventarioService>();

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(opciones =>
    {
        opciones.LoginPath = "/Usuario/Login";
        opciones.AccessDeniedPath = "/Usuario/AccesoDenegado";
        opciones.Cookie.HttpOnly = true;
        opciones.Cookie.IsEssential = true;
        opciones.SlidingExpiration = true;

        // Si el usuario fue inhabilitado (o eliminado), se cierra su sesión
        // en la siguiente petición, aunque su cookie siga vigente.
        opciones.Events = new CookieAuthenticationEvents
        {
            OnValidatePrincipal = async contexto =>
            {
                var valor = contexto.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
                bool activo = false;

                if (int.TryParse(valor, out var idUsuario))
                {
                    var bd = contexto.HttpContext.RequestServices
                        .GetRequiredService<BibliotecaDbContext>();
                    activo = await bd.Usuarios
                        .AsNoTracking()
                        .AnyAsync(u => u.IdUsuario == idUsuario && u.Estado);
                }

                if (!activo)
                {
                    contexto.RejectPrincipal();
                    await contexto.HttpContext.SignOutAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme);
                }
            }
        };
    });

var app = builder.Build();

// Crear los roles que falten.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<BibliotecaDbContext>();

    await InicializadorDatos.InicializarAsync(context);
}

// Crear usuarios de prueba solo en desarrollo.
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var context = scope.ServiceProvider
        .GetRequiredService<BibliotecaDbContext>();

    var hasher = scope.ServiceProvider
        .GetRequiredService<IPasswordHasher<Usuario>>();

    var usuariosPrueba = new[]
    {
        new
        {
            NombreUsuario = "admin.prueba",
            Nombre = "Administrador",
            Apellido = "Prueba",
            Correo = "admin.prueba@lovely.local",
            Telefono = "999999999",
            NombreRol = "Administrador",
            Contrasena = "LovelyDemo2026!"
        },
        new
        {
            NombreUsuario = "cajero.prueba",
            Nombre = "Cajero",
            Apellido = "Prueba",
            Correo = "cajero.prueba@lovely.local",
            Telefono = "999999998",
            NombreRol = "Cajero",
            Contrasena = "LovelyCaja2026!"
        },
        new
        {
            NombreUsuario = "mozo.prueba",
            Nombre = "Mozo",
            Apellido = "Prueba",
            Correo = "mozo.prueba@lovely.local",
            Telefono = "999999997",
            NombreRol = "Mozo",
            Contrasena = "LovelyMozo2026!"
        },
        new
        {
            NombreUsuario = "cocinero.prueba",
            Nombre = "Cocinero",
            Apellido = "Prueba",
            Correo = "cocinero.prueba@lovely.local",
            Telefono = "999999996",
            NombreRol = "Cocinero",
            Contrasena = "LovelyCocina2026!"
        }
    };

    foreach (var datos in usuariosPrueba)
    {
        var existeUsuario = await context.Usuarios
            .AnyAsync(u => u.NombreUsuario == datos.NombreUsuario);

        if (existeUsuario)
            continue;

        var rol = await context.Roles
            .FirstOrDefaultAsync(r => r.NombreRol == datos.NombreRol);

        if (rol == null)
            continue;

        var usuario = new Usuario
        {
            NombreUsuario = datos.NombreUsuario,
            Nombre = datos.Nombre,
            Apellido = datos.Apellido,
            Correo = datos.Correo,
            Telefono = datos.Telefono,
            Estado = true,
            IdRol = rol.IdRol
        };

        usuario.Contrasena = hasher.HashPassword(
            usuario,
            datos.Contrasena);

        context.Usuarios.Add(usuario);
    }

    await context.SaveChangesAsync();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapHub<PolleriaLovely.Hubs.PedidosHub>("/hubs/pedidos");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Usuario}/{action=Login}/{id?}")
    .WithStaticAssets();

app.Run();
