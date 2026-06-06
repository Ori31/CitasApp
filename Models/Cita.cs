namespace CitasApp.Models
{
    public class Cita
    {
        public int Id { get; set; }

        public int pacienteId { get; set; }

        public int medicoId { get; set; }

        public DateOnly fecha {  get; set; }
        public TimeOnly hora {  get; set; }
        public string motivo { get; set; }
        public string estado { get; set; }

        public Paciente? Paciente { get; set; }
        public Medico? Medico { get; set; }
    }
}
