using API_Vitali.Modelo;
using System.Text.Json;

namespace API_Vitali.Servicios
{
    public class CitaService
    {
        private List<Cita> citas;

        private readonly string archivoCitas;

        private readonly PacienteService pacienteService;
        private readonly MedicoService medicoService;

        public CitaService(
            PacienteService pacienteService,
            MedicoService medicoService)
        {
            this.pacienteService = pacienteService;
            this.medicoService = medicoService;

            string rutaBase = Path.Combine(
                AppContext.BaseDirectory,
                "Archivos"
            );

            Directory.CreateDirectory(rutaBase);

            archivoCitas = Path.Combine(
                rutaBase,
                "citas.json"
            );

            citas = new List<Cita>();

            CargarDatos();
        }

        // Obtener todas las citas
        public List<Cita> GetCitas()
        {
            return citas;
        }

        // Buscar cita por ID
        public Cita? BuscarCita(int id)
        {
            return citas.FirstOrDefault(c => c.Id == id);
        }

        // Validar que exista el paciente
        private bool ExistePaciente(int idPaciente)
        {
            return pacienteService.GetPacientes()
                .Any(p => p.Id == idPaciente);
        }

        // Validar que exista el médico y esté activo
        private bool ExisteMedicoActivo(int idMedico)
        {
            return medicoService.GetMedicos()
                .Any(m => m.Id == idMedico &&
                          m.Estado == "Activo");
        }

        // Validar disponibilidad del médico
        private bool MedicoDisponible(
            int idMedico,
            DateTime fecha,
            TimeSpan hora,
            int? idCitaExcluir = null)
        {
            return !citas.Any(c =>
                c.Id != idCitaExcluir &&
                c.IdMedico == idMedico &&
                c.Fecha.HasValue &&
                c.Fecha.Value.Date == fecha.Date &&
                c.Hora == hora &&
                c.Estado != "Cancelada");
        }

        // Agregar cita
        public bool AgregarCita(Cita cita)
        {
            if (!cita.IdPaciente.HasValue ||
                !cita.IdMedico.HasValue ||
                !cita.Fecha.HasValue ||
                !cita.Hora.HasValue)
            {
                return false;
            }

            if (!ExistePaciente(cita.IdPaciente.Value))
                return false;

            if (!ExisteMedicoActivo(cita.IdMedico.Value))
                return false;

            if (!MedicoDisponible(
                cita.IdMedico.Value,
                cita.Fecha.Value,
                cita.Hora.Value))
            {
                return false;
            }

            if (cita.Estado != "Confirmada" &&
                cita.Estado != "Cancelada" &&
                cita.Estado != "Pendiente")
            {
                return false;
            }

            if (cita.Hora.Value < TimeSpan.Zero ||
                cita.Hora.Value >= TimeSpan.FromDays(1))
            {
                return false;
            }

            cita.Id = citas.Count == 0
                ? 1
                : citas.Max(c => c.Id) + 1;

            citas.Add(cita);

            GuardarCitas();

            return true;
        }

        // Actualizar cita
        public bool ActualizarCita(int id, Cita datos)
        {
            Cita? cita = BuscarCita(id);

            if (cita == null)
                return false;

            int? idPaciente = datos.IdPaciente ?? cita.IdPaciente;
            int? idMedico = datos.IdMedico ?? cita.IdMedico;
            DateTime? fecha = datos.Fecha ?? cita.Fecha;
            TimeSpan? hora = datos.Hora ?? cita.Hora;
            string? estado = datos.Estado ?? cita.Estado;

            if (!idPaciente.HasValue ||
                !idMedico.HasValue ||
                !fecha.HasValue ||
                !hora.HasValue)
            {
                return false;
            }

            if (!ExistePaciente(idPaciente.Value))
                return false;

            if (!ExisteMedicoActivo(idMedico.Value))
                return false;

            if (estado != "Confirmada" &&
                estado != "Cancelada" &&
                estado != "Pendiente")
            {
                return false;
            }

            if (hora.Value < TimeSpan.Zero ||
                hora.Value >= TimeSpan.FromDays(1))
            {
                return false;
            }

            if (!MedicoDisponible(
                idMedico.Value,
                fecha.Value,
                hora.Value,
                id))
            {
                return false;
            }

            // Actualizar únicamente valores no nulos
            if (datos.IdPaciente.HasValue)
                cita.IdPaciente = datos.IdPaciente;

            if (datos.IdMedico.HasValue)
                cita.IdMedico = datos.IdMedico;

            if (datos.Fecha.HasValue)
                cita.Fecha = datos.Fecha;

            if (datos.Hora.HasValue)
                cita.Hora = datos.Hora;

            if (datos.Especialidad != null)
                cita.Especialidad = datos.Especialidad;

            if (datos.Estado != null)
                cita.Estado = datos.Estado;

            GuardarCitas();

            return true;
        }

        // Eliminar cita
        public bool EliminarCita(int id)
        {
            Cita? cita = BuscarCita(id);

            if (cita == null)
                return false;

            citas.Remove(cita);

            GuardarCitas();

            return true;
        }

        // Guardar citas en JSON
        private void GuardarCitas()
        {
            string json = JsonSerializer.Serialize(
                citas,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                }
            );

            File.WriteAllText(archivoCitas, json);
        }

        // Cargar citas desde JSON
        private void CargarDatos()
        {
            if (File.Exists(archivoCitas))
            {
                string json = File.ReadAllText(archivoCitas);

                citas =
                    JsonSerializer.Deserialize<List<Cita>>(json)
                    ?? new List<Cita>();
            }
        }
    }
}