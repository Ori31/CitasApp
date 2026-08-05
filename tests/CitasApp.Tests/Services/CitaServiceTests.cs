using CitasApp.Data.Repositories;
using CitasApp.Models;
using CitasApp.Services;

namespace CitasApp.Tests.Services;

public class CitaServiceTests
{
    private readonly CitaService _service;

    public CitaServiceTests()
    {
        _service = new CitaService(new CitaRepository(), new PacienteRepository(), new MedicoRepository());
    }

    [Fact]
    public void ObtenerTodasConDatos_VinculaPacienteYMedico()
    {
        var citas = _service.ObtenerTodasConDatos().ToList();

        Assert.Equal(3, citas.Count);
        Assert.All(citas, c =>
        {
            Assert.NotNull(c.Paciente);
            Assert.NotNull(c.Medico);
        });
        Assert.Equal("Ana García", citas[0].Paciente!.Nombre);
        Assert.Equal("Dr. Carlos Reyes", citas[0].Medico!.Nombre);
    }

    [Fact]
    public void ObtenerPorPacienteConDatos_FiltraYVinculaDatos()
    {
        var citas = _service.ObtenerPorPacienteConDatos(2).ToList();

        Assert.Single(citas);
        Assert.Equal("Luis Martínez", citas[0].Paciente!.Nombre);
        Assert.Equal("Dra. Patricia Vega", citas[0].Medico!.Nombre);
    }

    [Fact]
    public void ObtenerNombrePaciente_DevuelveElNombreCorrecto()
    {
        Assert.Equal("María López", _service.ObtenerNombrePaciente(3));
    }

    [Fact]
    public void ObtenerNombrePaciente_DevuelveDesconocidoSiNoExiste()
    {
        Assert.Equal("Desconocido", _service.ObtenerNombrePaciente(999));
    }
}
