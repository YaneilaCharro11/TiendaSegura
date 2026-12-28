using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using TiendaSegura.Models;

namespace TiendaSegura.Controllers;

[Authorize]
public class ClientesController : Controller
{
    private readonly string _cadena;

    public ClientesController(IConfiguration config)
    {
        _cadena = config.GetConnectionString("Tienda")!;
    }

    // Ejecuta un SELECT y devuelve la lista de clientes
    private List<Cliente> Consultar(string sql)
    {
        var lista = new List<Cliente>();
        using var cn = new SqlConnection(_cadena);
        cn.Open();
        using var cmd = new SqlCommand(sql, cn);
        using var dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            lista.Add(new Cliente
            {
                Id = dr.GetInt32(0),
                Nombre = dr.GetString(1),
                Cedula = dr.GetString(2),
                Correo = dr.IsDBNull(3) ? null : dr.GetString(3),
                Telefono = dr.IsDBNull(4) ? null : dr.GetString(4)
            });
        }
        return lista;
    }

    // Ejecuta INSERT, UPDATE o DELETE
    private void Ejecutar(string sql)
    {
        using var cn = new SqlConnection(_cadena);
        cn.Open();
        using var cmd = new SqlCommand(sql, cn);
        cmd.ExecuteNonQuery();
    }

    // LISTA + BÚSQUEDA (Accesible para Admin y Vendedor)
    public IActionResult Index(string? buscar)
    {
        string sql = "SELECT Id, Nombre, Cedula, Correo, Telefono FROM Clientes";
        if (!string.IsNullOrEmpty(buscar))
        {
            sql += $" WHERE Nombre LIKE '%{buscar}%'";
        }
        ViewBag.Buscar = buscar;
        return View(Consultar(sql));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public IActionResult Crear()
    {
        return View(new Cliente());
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public IActionResult Crear(Cliente c)
    {
        Ejecutar($"INSERT INTO Clientes (Nombre, Cedula, Correo, Telefono) VALUES ('{c.Nombre}', '{c.Cedula}', '{c.Correo}', '{c.Telefono}')");
        return RedirectToAction("Index");
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public IActionResult Editar(int id)
    {
        var c = Consultar($"SELECT Id, Nombre, Cedula, Correo, Telefono FROM Clientes WHERE Id = {id}").FirstOrDefault();
        if (c == null) return NotFound();
        return View(c);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public IActionResult Editar(Cliente c)
    {
        Ejecutar($"UPDATE Clientes SET Nombre = '{c.Nombre}', Cedula = '{c.Cedula}', Correo = '{c.Correo}', Telefono = '{c.Telefono}' WHERE Id = {c.Id}");
        return RedirectToAction("Index");
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public IActionResult Eliminar(int id)
    {
        Ejecutar($"DELETE FROM Clientes WHERE Id = {id}");
        return RedirectToAction("Index");
    }
}