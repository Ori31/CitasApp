using CitasApp.Data.Repositories;

namespace CitasApp.Tests.Repositories;

public class MedicoRepositoryTests
{
    private readonly MedicoRepository _repository = new();

    [Fact]
    public void GetAll_DevuelveLosTresMedicosIniciales()
    {
        var medicos = _repository.GetAll().ToList();

        Assert.Equal(3, medicos.Count);
        Assert.Contains(medicos, m => m.Nombre == "Dra. Patricia Vega");
    }

    [Fact]
    public void GetById_DevuelveMedicoExistente()
    {
        var medico = _repository.GetById(1);

        Assert.NotNull(medico);
        Assert.Equal("Dr. Carlos Reyes", medico!.Nombre);
    }

    [Fact]
    public void GetById_DevuelveNullCuandoNoExiste()
    {
        var medico = _repository.GetById(500);

        Assert.Null(medico);
    }

    [Fact]
    public void Add_AsignaSiguienteIdYAlmacenaElMedico()
    {
        var nuevo = new CitasApp.Models.Medico
        {
            Nombre = "Dr. Test",
            Especialidad = "Dermatología",
            NumeroLicencia = "DE-99999"
        };

        _repository.Add(nuevo);

        Assert.Equal(4, nuevo.Id);
        Assert.Equal(4, _repository.GetAll().Count());
        Assert.Equal("DE-99999", _repository.GetById(4)!.NumeroLicencia);
    }
}
