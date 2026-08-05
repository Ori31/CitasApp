using CitasApp.Models;

namespace CitasApp.Data.Repositories;

public class MedicoRepository : IMedicoRepository
{
    private readonly List<Medico> _medicos =
    [
        new Medico { Id = 1, Nombre = "Dr. Carlos Reyes", Especialidad = "Medicina General", NumeroLicencia = "MG-10421" },
        new Medico { Id = 2, Nombre = "Dra. Patricia Vega", Especialidad = "Pediatría", NumeroLicencia = "PD-20835" },
        new Medico { Id = 3, Nombre = "Dr. Roberto Sánchez", Especialidad = "Cardiología", NumeroLicencia = "CA-30117" }
    ];

    public IEnumerable<Medico> GetAll() => _medicos;

    public Medico? GetById(int id) => _medicos.FirstOrDefault(m => m.Id == id);

    public void Add(Medico medico)
    {
        medico.Id = _medicos.Count > 0 ? _medicos.Max(m => m.Id) + 1 : 1;
        _medicos.Add(medico);
    }
}
