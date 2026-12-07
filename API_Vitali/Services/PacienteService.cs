using API_Vitali.Modelo;
using System.Text.Json;

namespace API_Vitali.Servicios
{
    public class PacienteService
    {
        private List<Paciente> pacientes;

        private readonly string archivoPacientes;

        public PacienteService()
        {
            string rutaBase = Path.Combine(
                AppContext.BaseDirectory,
                "Archivos"
            );

            Directory.CreateDirectory(rutaBase);

            archivoPacientes = Path.Combine(
                rutaBase,
                "pacientes.json"
            );

            pacientes = new List<Paciente>();

            CargarDatos();
        }

        // Obtener todos los pacientes
        public List<Paciente> GetPacientes()
        {
            return pacientes;
        }

        // Buscar paciente por cédula
        public Paciente? BuscarPaciente(string cedula)
        {
            return pacientes.FirstOrDefault(
                p => p.Cedula == cedula
            );
        }

        // Agregar paciente
        public bool AgregarPaciente(Paciente paciente)
        {
            if (BuscarPaciente(paciente.Cedula ?? "") != null)
            {
                return false;
            }

            paciente.Id = pacientes.Count == 0
                ? 1
                : pacientes.Max(p => p.Id) + 1;

            paciente.FechaRegistro = DateTime.Now;

            pacientes.Add(paciente);

            GuardarPacientes();

            return true;
        }

        // Actualizar paciente
        public bool ActualizarPaciente(
            string cedula,
            Paciente datos)
        {
            Paciente? paciente = BuscarPaciente(cedula);

            if (paciente == null)
            {
                return false;
            }

            if (datos.Nombre != null)
                paciente.Nombre = datos.Nombre;

            if (datos.FechaNacimiento != null)
                paciente.FechaNacimiento = datos.FechaNacimiento;

            if (datos.Genero != null)
                paciente.Genero = datos.Genero;

            if (datos.Direccion != null)
                paciente.Direccion = datos.Direccion;

            if (datos.Telefono != null)
                paciente.Telefono = datos.Telefono;

            if (datos.Correo != null)
                paciente.Correo = datos.Correo;

            if (datos.EstadoClinico != null)
                paciente.EstadoClinico = datos.EstadoClinico;

            GuardarPacientes();

            return true;
        }

        // Eliminar paciente
        public bool EliminarPaciente(string cedula)
        {
            Paciente? paciente = BuscarPaciente(cedula);

            if (paciente == null)
            {
                return false;
            }

            pacientes.Remove(paciente);

            GuardarPacientes();

            return true;
        }

        // Guardar información en JSON
        private void GuardarPacientes()
        {
            string json = JsonSerializer.Serialize(
                pacientes,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                }
            );

            File.WriteAllText(archivoPacientes, json);
        }

        // Cargar información desde JSON
        private void CargarDatos()
        {
            if (File.Exists(archivoPacientes))
            {
                string json = File.ReadAllText(
                    archivoPacientes
                );

                pacientes =
                    JsonSerializer.Deserialize<List<Paciente>>(json)
                    ?? new List<Paciente>();
            }
        }
    }
}