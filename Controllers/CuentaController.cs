using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace TiendaSegura.Controllers;

public class CuentaController : Controller
{
    private readonly string _cadena;

    public CuentaController(IConfiguration config)
    {
        _cadena = config.GetConnectionString("Tienda")!;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    // C1 - AUTENTICACIÓN SEGURA: hash BCrypt + bloqueo tras 3 intentos fallidos
    [HttpPost]
    public async Task<IActionResult> Login(string usuario, string contrasena)
    {
        using var cn = new SqlConnection(_cadena);
        cn.Open();

        // 1. Buscar al usuario (solo por nombre; la contraseña se verifica con BCrypt)
        string? hash = null, rol = null;
        DateTime? bloqueadoHasta = null;
        using (var cmd = new SqlCommand("SELECT Contrasena, Rol, BloqueadoHasta FROM Usuarios WHERE Usuario = @u", cn))
        {
            cmd.Parameters.AddWithValue("@u", usuario ?? "");
            using var dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                hash = dr.GetString(0);
                rol = dr.GetString(1);
                bloqueadoHasta = dr.IsDBNull(2) ? null : dr.GetDateTime(2);
            }
        }

        if (hash == null)
        {
            ViewBag.Error = "Usuario o contraseña incorrectos";
            return View();
        }

        // 2. ¿La cuenta está bloqueada?
        if (bloqueadoHasta > DateTime.Now)
        {
            ViewBag.Error = $"Cuenta bloqueada por intentos fallidos. Intente después de las {bloqueadoHasta:HH:mm}.";
            return View();
        }

        // 3. Verificar la contraseña contra el hash
        if (BCrypt.Net.BCrypt.Verify(contrasena ?? "", hash))
        {
            using (var ok = new SqlCommand("UPDATE Usuarios SET IntentosFallidos = 0, BloqueadoHasta = NULL WHERE Usuario = @u", cn))
            {
                ok.Parameters.AddWithValue("@u", usuario);
                ok.ExecuteNonQuery();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, usuario!),
                new Claim(ClaimTypes.Role, rol!)
            };
            var identidad = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identidad),
                new AuthenticationProperties { IsPersistent = false });

            return RedirectToAction("Index", "Clientes");
        }

        // 4. Contraseña incorrecta: sumar intento y bloquear 5 minutos al tercero
        using (var fallo = new SqlCommand(@"
            UPDATE Usuarios
            SET IntentosFallidos = IntentosFallidos + 1,
                BloqueadoHasta = CASE WHEN IntentosFallidos + 1 >= 3
                                      THEN DATEADD(MINUTE, 5, GETDATE()) ELSE NULL END
            OUTPUT inserted.BloqueadoHasta
            WHERE Usuario = @u", cn))
        {
            fallo.Parameters.AddWithValue("@u", usuario);
            var resultado = fallo.ExecuteScalar();
            if (resultado != null && resultado != DBNull.Value)
            {
                ViewBag.Error = "Demasiados intentos fallidos. La cuenta se bloqueó por 5 minutos.";
                return View();
            }
        }

        ViewBag.Error = "Usuario o contraseña incorrectos";
        return View();
    }

    // C2 - CERRAR SESIÓN: elimina la cookie de sesión
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Salir()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }
}