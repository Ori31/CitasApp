using CitasApp.Data.Repositories;
using CitasApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace CitasApp.Controllers;

public class PacienteController : Controller
{
    private readonly IPacienteRepository _pacienteRepository;

    public PacienteController(IPacienteRepository pacienteRepository)
    {
        _pacienteRepository = pacienteRepository;
    }

    public IActionResult Index()
    {
        return View(_pacienteRepository.GetAll());
    }

    public IActionResult Detalle(int id)
    {
        var paciente = _pacienteRepository.GetById(id);
        if (paciente == null)
        {
            return NotFound();
        }
        return View(paciente);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Paciente paciente)
    {
        if (!ModelState.IsValid)
        {
            return View(paciente);
        }

        _pacienteRepository.Add(paciente);
        return RedirectToAction(nameof(Index));
    }
}
