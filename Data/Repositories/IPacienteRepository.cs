using CitasApp.Models;

namespace CitasApp.Data.Repositories;

public interface IPacienteRepository
{
    IEnumerable<Paciente> GetAll();
    Paciente? GetById(int id);
    void Add(Paciente paciente);
}
