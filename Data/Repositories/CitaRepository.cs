using CitasApp.Models;

namespace CitasApp.Data.Repositories;

public class CitaRepository : ICitaRepository
{
    private readonly List<Cita> _citas =
    [
        new Cita { Id = 1, PacienteId = 1, MedicoId = 1, Fecha = new DateOnly(2026, 6, 1), Hora = new TimeOnly(9, 0), Motivo = "Consulta general", Estado = EstadoCita.Confirmada },
        new Cita { Id = 2, PacienteId = 2, MedicoId = 2, Fecha = new DateOnly(2026, 6, 1), Hora = new TimeOnly(10, 0), Motivo = "Revisión de resultados", Estado = EstadoCita.Pendiente },
        new Cita { Id = 3, PacienteId = 3, MedicoId = 1, Fecha = new DateOnly(2026, 6, 3), Hora = new TimeOnly(11, 0), Motivo = "Primera consulta", Estado = EstadoCita.Pendiente }
    ];

    public IEnumerable<Cita> GetAll() => _citas;

    public IEnumerable<Cita> GetByPacienteId(int pacienteId) =>
        _citas.Where(c => c.PacienteId == pacienteId).ToList();
}
