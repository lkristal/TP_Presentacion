using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using GrupoWeb.Models;

namespace GrupoWeb.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        Grupo grupo = new Grupo();
        ViewBag.Grupo = grupo.DevolverIntegrantes();
        return View();
    }

    public IActionResult GetIntegrante(int dni)
    {
        Grupo grupo = new Grupo();
        Integrante integrante = grupo.GetIntegrante(dni);
        ViewBag.Integrante = integrante;
        return View("infoIntegrante");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
