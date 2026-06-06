using Microsoft.AspNetCore.Mvc;
using CitasApp.Models;

namespace CitasApp.Controllers
{
    public class CitaController : Controller
    {
        // Datos simulados en memoria según el documento
        private static List<Cita> Citas = new List<Cita>
        {
            new Cita { Id = 1, pacienteId = 1, medicoId = 1, fecha = new DateOnly(2026, 6, 1), hora = new TimeOnly(9, 0), motivo = "Consulta general", estado = "Confirmada" },
            new Cita { Id = 2, pacienteId = 2, medicoId = 2, fecha = new DateOnly(2026, 6, 1), hora = new TimeOnly(10, 0), motivo = "Revisión de resultados", estado = "Pendiente" },
            new Cita { Id = 3, pacienteId = 3, medicoId = 1, fecha = new DateOnly(2026, 6, 3), hora = new TimeOnly(11, 0), motivo = "Primera consulta", estado = "Pendiente" }
        };

        // GET: Cita/Index
        public IActionResult Index()
        {
            // Vinculamos los nombres consultando las listas de los otros controladores
            foreach (var cita in Citas)
            {
                cita.Paciente = PacienteController.Pacientes.FirstOrDefault(p => p.Id == cita.pacienteId);
                cita.Medico = MedicoController.Medicos.FirstOrDefault(m => m.Id == cita.medicoId);
            }

            return View(Citas);
        }

        // GET: Cita/PorPaciente/1
        public IActionResult PorPaciente(int pacienteId)
        {
            // Filtramos las citas que pertenecen a este paciente específico
            var citasFiltradas = Citas.Where(c => c.pacienteId == pacienteId).ToList();

            // Vinculamos los objetos completos para mostrar nombres en la vista filtrada
            foreach (var cita in citasFiltradas)
            {
                cita.Paciente = PacienteController.Pacientes.FirstOrDefault(p => p.Id == cita.pacienteId);
                cita.Medico = MedicoController.Medicos.FirstOrDefault(m => m.Id == cita.medicoId);
            }

            // Opcional: enviamos el nombre del paciente mediante ViewBag para el título de la vista
            var paciente = PacienteController.Pacientes.FirstOrDefault(p => p.Id == pacienteId);
            ViewBag.NombrePaciente = paciente != null ? $"{paciente.nombre}" : "Desconocido";

            return View(citasFiltradas);
        }
    }
}