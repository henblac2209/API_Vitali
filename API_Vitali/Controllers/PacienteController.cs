using API_Vitali.Modelo;
using API_Vitali.Servicios;
using Microsoft.AspNetCore.Mvc;
using API_Vitali.Autenticacion;

namespace API_Vitali.Controllers
{
    [BasicAuthentication]
    [Route("api/[controller]")]
    [ApiController]
    public class PacienteController : ControllerBase
    {
        private readonly PacienteService pacienteService;

        public PacienteController(PacienteService service)
        {
            pacienteService = service;
        }

        // GET: api/Paciente
        [HttpGet]
        public ActionResult<List<Paciente>> Get()
        {
            return Ok(pacienteService.GetPacientes());
        }

        // GET: api/Paciente/cedula/123456789
        [HttpGet("cedula/{cedula}")]
        public ActionResult<Paciente> GetPorCedula(string cedula)
        {
            Paciente? paciente = pacienteService.BuscarPaciente(cedula);

            if (paciente == null)
            {
                return NotFound(new
                {
                    mensaje = "Paciente no encontrado."
                });
            }

            return Ok(paciente);
        }

        // POST: api/Paciente
        [HttpPost]
        public IActionResult Post([FromBody] Paciente paciente)
        {
            if (string.IsNullOrWhiteSpace(paciente.Nombre) ||
                string.IsNullOrWhiteSpace(paciente.Cedula))
            {
                return BadRequest(new
                {
                    mensaje = "El nombre y la cédula son obligatorios."
                });
            }

            bool agregado = pacienteService.AgregarPaciente(paciente);

            if (!agregado)
            {
                return Conflict(new
                {
                    mensaje = "Ya existe un paciente con esa cédula."
                });
            }

            return CreatedAtAction(
                nameof(GetPorCedula),
                new { cedula = paciente.Cedula },
                paciente
            );
        }

        // PUT: api/Paciente/123456789
        [HttpPut("{cedula}")]
        public IActionResult Put(
            string cedula,
            [FromBody] Paciente paciente)
        {
            bool actualizado =
                pacienteService.ActualizarPaciente(cedula, paciente);

            if (!actualizado)
            {
                return NotFound(new
                {
                    mensaje = "Paciente no encontrado."
                });
            }

            return Ok(new
            {
                mensaje = "Paciente actualizado correctamente."
            });
        }

        // DELETE: api/Paciente/123456789
        [HttpDelete("{cedula}")]
        public IActionResult Delete(string cedula)
        {
            bool eliminado =
                pacienteService.EliminarPaciente(cedula);

            if (!eliminado)
            {
                return NotFound(new
                {
                    mensaje = "Paciente no encontrado."
                });
            }

            return Ok(new
            {
                mensaje = "Paciente eliminado correctamente."
            });
        }
    }
}