namespace API_Vitali.Modelo
{
    public class Cita
    {
        public int Id { get; set; }

        public int? IdPaciente { get; set; }

        public int? IdMedico { get; set; }

        public DateTime? Fecha { get; set; }

        public TimeSpan? Hora { get; set; }

        public string? Especialidad { get; set; }

        public string? Estado { get; set; }
    }
}