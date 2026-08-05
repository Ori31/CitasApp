using CitasApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace CitasApp.Controllers;

public class CitaController : Controller
{
    private readonly ICitaService _citaService;

    public CitaController(ICitaService citaService)
    {
        _citaService = citaService;
    }

    public IActionResult Index()
    {
        return View(_citaService.ObtenerTodasConDatos());
    }

    public IActionResult PorPaciente(int pacienteId)
    {
        ViewBag.NombrePaciente = _citaService.ObtenerNombrePaciente(pacienteId);
        return View(_citaService.ObtenerPorPacienteConDatos(pacienteId));
    }
}
