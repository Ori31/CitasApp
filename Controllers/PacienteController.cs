using Microsoft.AspNetCore.Mvc;
using CitasApp.Models;

namespace CitasApp.Controllers
{
    public class PacienteController : Controller
    {
        // Datos simulados en memoria según el documento
        public static List<Paciente> Pacientes = new List<Paciente>
        {
            new Paciente { Id = 1, nombre = "Ana García", email = "ana@mail.com", telefono = "555-0001" },
            new Paciente { Id = 2, nombre = "Luis Martínez", email = "luis@mail.com", telefono = "555-0002" },
            new Paciente { Id = 3, nombre = "María López", email = "maria@mail.com", telefono = "555-0003" }
        };

        // GET: Paciente/Index
        public IActionResult Index()
        {
            return View(Pacientes);
        }

        // GET: Paciente/Detalle/5
        public IActionResult Detalle(int id)
        {
            var paciente = Pacientes.FirstOrDefault(p => p.Id == id);
            if (paciente == null)
            {
                return NotFound();
            }
            return View(paciente);
        }
    }
}