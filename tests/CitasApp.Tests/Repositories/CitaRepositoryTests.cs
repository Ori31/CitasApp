using CitasApp.Data.Repositories;

namespace CitasApp.Tests.Repositories;

public class CitaRepositoryTests
{
    private readonly CitaRepository _repository = new();

    [Fact]
    public void GetAll_DevuelveLasTresCitasIniciales()
    {
        var citas = _repository.GetAll().ToList();

        Assert.Equal(3, citas.Count);
    }

    [Fact]
    public void GetByPacienteId_FiltraLasCitasDelPaciente()
    {
        var citas = _repository.GetByPacienteId(1).ToList();

        Assert.Single(citas);
        Assert.Equal(1, citas[0].PacienteId);
    }

    [Fact]
    public void GetByPacienteId_DevuelveListaVaciaSiNoHayCitas()
    {
        var citas = _repository.GetByPacienteId(999);

        Assert.Empty(citas);
    }
}
