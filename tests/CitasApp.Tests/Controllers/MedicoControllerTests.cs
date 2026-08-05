using CitasApp.Controllers;
using CitasApp.Data.Repositories;
using CitasApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace CitasApp.Tests.Controllers;

public class MedicoControllerTests
{
    private readonly MedicoController _controller;

    public MedicoControllerTests()
    {
        _controller = new MedicoController(new MedicoRepository());
    }

    [Fact]
    public void Index_DevuelveVistaConListaDeMedicos()
    {
        var result = _controller.Index() as ViewResult;

        Assert.NotNull(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Medico>>(result!.Model);
        Assert.Equal(3, model.Count());
    }

    [Fact]
    public void Detalle_DevuelveVistaConElMedicoExistente()
    {
        var result = _controller.Detalle(1) as ViewResult;

        Assert.NotNull(result);
        var medico = Assert.IsAssignableFrom<Medico>(result!.Model);
        Assert.Equal("Dr. Carlos Reyes", medico.Nombre);
    }

    [Fact]
    public void Detalle_DevuelveNotFoundSiElMedicoNoExiste()
    {
        var result = _controller.Detalle(999);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public void Create_PostValido_AgregaMedicoYRedirigeAlListado()
    {
        var nuevo = new Medico { Nombre = "Dra. Test", Especialidad = "Dermatología", NumeroLicencia = "DE-00001" };

        var result = _controller.Create(nuevo);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(MedicoController.Index), redirect.ActionName);
    }
}
