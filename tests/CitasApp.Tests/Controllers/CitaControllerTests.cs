using CitasApp.Controllers;
using CitasApp.Data.Repositories;
using CitasApp.Models;
using CitasApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace CitasApp.Tests.Controllers;

public class CitaControllerTests
{
    private readonly CitaController _controller;

    public CitaControllerTests()
    {
        var service = new CitaService(new CitaRepository(), new PacienteRepository(), new MedicoRepository());
        _controller = new CitaController(service);
    }

    [Fact]
    public void Index_DevuelveVistaConCitasVinculadas()
    {
        var result = _controller.Index() as ViewResult;

        Assert.NotNull(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Cita>>(result!.Model).ToList();
        Assert.Equal(3, model.Count);
        Assert.All(model, c => Assert.NotNull(c.Paciente));
    }

    [Fact]
    public void PorPaciente_FiltraYEstableceNombreEnViewBag()
    {
        var result = _controller.PorPaciente(1) as ViewResult;

        Assert.NotNull(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Cita>>(result!.Model).ToList();
        Assert.Single(model);
        Assert.Equal("Ana García", _controller.ViewBag.NombrePaciente);
    }

    [Fact]
    public void PorPaciente_PacienteInexistente_UsaDesconocidoYListaVacia()
    {
        var result = _controller.PorPaciente(999) as ViewResult;

        Assert.NotNull(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Cita>>(result!.Model);
        Assert.Empty(model);
        Assert.Equal("Desconocido", _controller.ViewBag.NombrePaciente);
    }
}
