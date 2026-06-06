using Microsoft.AspNetCore.Mvc;
using CitasApp.Models;

namespace CitasApp.Controllers
{
    public class MedicoController : Controller
    {
        // Datos simulados en memoria según el documento
        public static List<Medico> Medicos = new List<Medico>
        {
            new Medico { Id = 1, nombre = "Dr. Carlos Reyes", especialidad = "Medicina General", NumeroLicencia = "MG-10421" },
            new Medico { Id = 2, nombre = "Dra. Patricia Vega", especialidad = "Pediatría", NumeroLicencia = "PD-20835" },
            new Medico { Id = 3, nombre = "Dr. Roberto Sánchez", especialidad = "Cardiología", NumeroLicencia = "CA-30117" }
        };

        // GET: Medico/Index
        public IActionResult Index()
        {
            return View(Medicos);
        }

        // GET: Medico/Detalle/5
        public IActionResult Detalle(int id)
        {
            var medico = Medicos.FirstOrDefault(m => m.Id == id);
            if (medico == null)
            {
                return NotFound();
            }
            return View(medico);
        }
    }
}