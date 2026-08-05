using CitasApp.Models;

namespace CitasApp.Data.Repositories;

public class PacienteRepository : IPacienteRepository
{
    private readonly List<Paciente> _pacientes =
    [
        new Paciente { Id = 1, Nombre = "Ana García", Email = "ana@mail.com", Telefono = "555-0001" },
        new Paciente { Id = 2, Nombre = "Luis Martínez", Email = "luis@mail.com", Telefono = "555-0002" },
        new Paciente { Id = 3, Nombre = "María López", Email = "maria@mail.com", Telefono = "555-0003" }
    ];

    public IEnumerable<Paciente> GetAll() => _pacientes;

    public Paciente? GetById(int id) => _pacientes.FirstOrDefault(p => p.Id == id);

    public void Add(Paciente paciente)
    {
        paciente.Id = _pacientes.Count > 0 ? _pacientes.Max(p => p.Id) + 1 : 1;
        _pacientes.Add(paciente);
    }
}
