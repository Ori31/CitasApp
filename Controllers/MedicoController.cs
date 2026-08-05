using CitasApp.Data.Repositories;
using CitasApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace CitasApp.Controllers;

public class MedicoController : Controller
{
    private readonly IMedicoRepository _medicoRepository;

    public MedicoController(IMedicoRepository medicoRepository)
    {
        _medicoRepository = medicoRepository;
    }

    public IActionResult Index()
    {
        return View(_medicoRepository.GetAll());
    }

    public IActionResult Detalle(int id)
    {
        var medico = _medicoRepository.GetById(id);
        if (medico == null)
        {
            return NotFound();
        }
        return View(medico);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Medico medico)
    {
        if (!ModelState.IsValid)
        {
            return View(medico);
        }

        _medicoRepository.Add(medico);
        return RedirectToAction(nameof(Index));
    }
}
