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

    [HttpPost]
    public async Task<IActionResult> Login(string usuario, string contrasena)
    {
        // VULNERABLE: SQL concatenado y contraseña guardada en texto plano
        string sql = $"SELECT Usuario, Rol FROM Usuarios WHERE Usuario = '{usuario}' AND Contrasena = '{contrasena}'";

        using var cn = new SqlConnection(_cadena);
        cn.Open();
        using var cmd = new SqlCommand(sql, cn);
        using var dr = cmd.ExecuteReader();

        if (dr.Read())
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, dr.GetString(0)),
                new Claim(ClaimTypes.Role, dr.GetString(1))
            };
            var identidad = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identidad),
                new AuthenticationProperties { IsPersistent = true });

            return RedirectToAction("Index", "Clientes");
        }

        ViewBag.Error = "Usuario o contraseña incorrectos";
        return View();
    }

    [HttpGet]
    public IActionResult AccesoDenegado()
    {
        return View();
    }
}