using CitasApp.Controllers;
using CitasApp.Data.Repositories;
using CitasApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace CitasApp.Tests.Controllers;

public class PacienteControllerTests
{
    private readonly PacienteRepository _repository;
    private readonly PacienteController _controller;

    public PacienteControllerTests()
    {
        _repository = new PacienteRepository();
        _controller = new PacienteController(_repository);
    }

    [Fact]
    public void Index_DevuelveVistaConListaDePacientes()
    {
        var result = _controller.Index() as ViewResult;

        Assert.NotNull(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Paciente>>(result!.Model);
        Assert.Equal(3, model.Count());
    }

    [Fact]
    public void Detalle_DevuelveVistaConElPacienteExistente()
    {
        var result = _controller.Detalle(1) as ViewResult;

        Assert.NotNull(result);
        var paciente = Assert.IsAssignableFrom<Paciente>(result!.Model);
        Assert.Equal("Ana García", paciente.Nombre);
    }

    [Fact]
    public void Detalle_DevuelveNotFoundSiElPacienteNoExiste()
    {
        var result = _controller.Detalle(999);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public void Create_PostValido_AgregaPacienteYRedirigeAlListado()
    {
        var nuevo = new Paciente { Nombre = "Nuevo Paciente", Email = "nuevo@mail.com", Telefono = "555-1234" };

        var result = _controller.Create(nuevo);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(PacienteController.Index), redirect.ActionName);
        Assert.Equal(4, _repository.GetAll().Count());
        Assert.Equal("Nuevo Paciente", _repository.GetById(4)!.Nombre);
    }
}
