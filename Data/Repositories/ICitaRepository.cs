using CitasApp.Models;

namespace CitasApp.Data.Repositories;

public interface ICitaRepository
{
    IEnumerable<Cita> GetAll();
    IEnumerable<Cita> GetByPacienteId(int pacienteId);
}
