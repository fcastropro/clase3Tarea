using ClientesCrudWeb.Data;
using ClientesCrudWeb.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ClientesCrudWeb.Controllers;

public class ClientesController : Controller
{
    private readonly ClienteRepository _repository;

    public ClientesController(ClienteRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? busqueda)
    {
        ViewBag.Busqueda = busqueda;
        var clientes = await _repository.ObtenerTodosAsync(busqueda);
        return View(clientes);
    }

    [HttpGet]
    public IActionResult Crear()
    {
        return View(new Cliente());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(Cliente cliente)
    {
        if (!ModelState.IsValid)
        {
            return View(cliente);
        }
        await _repository.CrearAsync(cliente);
        TempData["Mensaje"] = "Cliente registrado correctamente";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var cliente = await _repository.ObtenerPorIdAsync(id);
        if (cliente == null)
        {
            return NotFound();
        }
        return View(cliente);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(Cliente cliente)
    {
        if (!ModelState.IsValid)
        {
            return View(cliente);
        }
        await _repository.ActualizarAsync(cliente);
        TempData["Mensaje"] = "Cliente actualizado correctamente";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Detalle(int id)
    {
        var cliente = await _repository.ObtenerPorIdAsync(id);
        if (cliente == null)
        {
            return NotFound();
        }
        return View(cliente);
    }

    [HttpGet]
    public async Task<IActionResult> Eliminar(int id)
    {
        var cliente = await _repository.ObtenerPorIdAsync(id);
        if (cliente == null)
        {
            return NotFound();
        }
        return View(cliente);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmarEliminar(int id)
    {
        await _repository.EliminarAsync(id);
        TempData["Mensaje"] = "Cliente eliminado correctamente";
        return RedirectToAction(nameof(Index));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
