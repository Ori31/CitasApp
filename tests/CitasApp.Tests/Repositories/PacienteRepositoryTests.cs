using CitasApp.Data.Repositories;

namespace CitasApp.Tests.Repositories;

public class PacienteRepositoryTests
{
    private readonly PacienteRepository _repository = new();

    [Fact]
    public void GetAll_DevuelveLosTresPacientesIniciales()
    {
        var pacientes = _repository.GetAll().ToList();

        Assert.Equal(3, pacientes.Count);
        Assert.Contains(pacientes, p => p.Nombre == "Ana García");
    }

    [Fact]
    public void GetById_DevuelvePacienteExistente()
    {
        var paciente = _repository.GetById(2);

        Assert.NotNull(paciente);
        Assert.Equal("Luis Martínez", paciente!.Nombre);
    }

    [Fact]
    public void GetById_DevuelveNullCuandoNoExiste()
    {
        var paciente = _repository.GetById(999);

        Assert.Null(paciente);
    }

    [Fact]
    public void Add_AsignaSiguienteIdYAlmacenaElPaciente()
    {
        var nuevo = new CitasApp.Models.Paciente
        {
            Nombre = "Test Usuario",
            Email = "test@mail.com",
            Telefono = "555-9999"
        };

        _repository.Add(nuevo);

        Assert.Equal(4, nuevo.Id);
        Assert.Equal(4, _repository.GetAll().Count());
        Assert.Equal("Test Usuario", _repository.GetById(4)!.Nombre);
    }
}
