using API_Vitali.Modelo;
using System.Text.Json;

namespace API_Vitali.Servicios
{
    public class MedicoService
    {
        private List<Medico> medicos;

        private readonly string archivoMedicos;

        public MedicoService()
        {
            string rutaBase = Path.Combine(
                AppContext.BaseDirectory,
                "Archivos"
            );

            Directory.CreateDirectory(rutaBase);

            archivoMedicos = Path.Combine(
                rutaBase,
                "medicos.json"
            );

            medicos = new List<Medico>();

            CargarDatos();
        }

        // Obtener todos los médicos
        public List<Medico> GetMedicos()
        {
            return medicos;
        }

        // Buscar médico por ID
        public Medico? BuscarMedico(int id)
        {
            return medicos.FirstOrDefault(
                m => m.Id == id
            );
        }

        // Agregar médico
        public bool AgregarMedico(Medico medico)
        {
            // Validar cédula profesional duplicada
            if (medicos.Any(m =>
                m.CedulaProfesional == medico.CedulaProfesional))
            {
                return false;
            }

            // Generar identificador automático
            medico.Id = medicos.Count == 0
                ? 1
                : medicos.Max(m => m.Id) + 1;

            medicos.Add(medico);

            GuardarMedicos();

            return true;
        }

        // Actualizar médico
        public bool ActualizarMedico(int id, Medico datos)
        {
            Medico? medico = BuscarMedico(id);

            if (medico == null)
            {
                return false;
            }

            if (datos.Nombre != null)
                medico.Nombre = datos.Nombre;

            if (datos.CedulaProfesional != null)
                medico.CedulaProfesional = datos.CedulaProfesional;

            if (datos.Especialidad != null)
                medico.Especialidad = datos.Especialidad;

            if (datos.Telefono != null)
                medico.Telefono = datos.Telefono;

            if (datos.Correo != null)
                medico.Correo = datos.Correo;

            if (datos.HorarioConsulta != null)
                medico.HorarioConsulta = datos.HorarioConsulta;

            if (datos.Estado != null)
                medico.Estado = datos.Estado;

            GuardarMedicos();

            return true;
        }

        // Eliminar médico
        public bool EliminarMedico(int id)
        {
            Medico? medico = BuscarMedico(id);

            if (medico == null)
            {
                return false;
            }

            medicos.Remove(medico);

            GuardarMedicos();

            return true;
        }

        // Guardar información en JSON
        private void GuardarMedicos()
        {
            string json = JsonSerializer.Serialize(
                medicos,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                }
            );

            File.WriteAllText(archivoMedicos, json);
        }

        // Cargar información desde JSON
        private void CargarDatos()
        {
            if (File.Exists(archivoMedicos))
            {
                string json = File.ReadAllText(
                    archivoMedicos
                );

                medicos =
                    JsonSerializer.Deserialize<List<Medico>>(json)
                    ?? new List<Medico>();
            }
        }
    }
}