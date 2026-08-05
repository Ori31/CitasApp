using CitasApp.Data.Repositories;
using CitasApp.Models;

namespace CitasApp.Services;

public interface ICitaService
{
    IEnumerable<Cita> ObtenerTodasConDatos();
    IEnumerable<Cita> ObtenerPorPacienteConDatos(int pacienteId);
    string ObtenerNombrePaciente(int pacienteId);
}

public class CitaService : ICitaService
{
    private readonly ICitaRepository _citaRepository;
    private readonly IPacienteRepository _pacienteRepository;
    private readonly IMedicoRepository _medicoRepository;

    public CitaService(ICitaRepository citaRepository, IPacienteRepository pacienteRepository, IMedicoRepository medicoRepository)
    {
        _citaRepository = citaRepository;
        _pacienteRepository = pacienteRepository;
        _medicoRepository = medicoRepository;
    }

    public IEnumerable<Cita> ObtenerTodasConDatos()
    {
        return _citaRepository.GetAll().Select(VincularDatos).ToList();
    }

    public IEnumerable<Cita> ObtenerPorPacienteConDatos(int pacienteId)
    {
        return _citaRepository.GetByPacienteId(pacienteId).Select(VincularDatos).ToList();
    }

    public string ObtenerNombrePaciente(int pacienteId)
    {
        return _pacienteRepository.GetById(pacienteId)?.Nombre ?? "Desconocido";
    }

    private Cita VincularDatos(Cita cita)
    {
        cita.Paciente = _pacienteRepository.GetById(cita.PacienteId);
        cita.Medico = _medicoRepository.GetById(cita.MedicoId);
        return cita;
    }
}
