using API_Vitali.Modelo;
using API_Vitali.Servicios;
using Microsoft.AspNetCore.Mvc;
using API_Vitali.Autenticacion;

namespace API_Vitali.Controllers
{
    [BasicAuthentication]
    [Route("api/[controller]")]
    [ApiController]
    public class CitaController : ControllerBase
    {
        private readonly CitaService citaService;

        public CitaController(CitaService service)
        {
            citaService = service;
        }

        // GET: api/Cita
        [HttpGet]
        public ActionResult<List<Cita>> Get()
        {
            return Ok(citaService.GetCitas());
        }

        // GET: api/Cita/1
        [HttpGet("{id}")]
        public ActionResult<Cita> GetPorId(int id)
        {
            Cita? cita = citaService.BuscarCita(id);

            if (cita == null)
            {
                return NotFound(new
                {
                    mensaje = "Cita médica no encontrada."
                });
            }

            return Ok(cita);
        }

        // POST: api/Cita
        [HttpPost]
        public IActionResult Post([FromBody] Cita cita)
        {
            if (!cita.IdPaciente.HasValue ||
                !cita.IdMedico.HasValue ||
                !cita.Fecha.HasValue ||
                !cita.Hora.HasValue ||
                string.IsNullOrWhiteSpace(cita.Especialidad))
            {
                return BadRequest(new
                {
                    mensaje = "Todos los datos de la cita son obligatorios."
                });
            }

            if (cita.Estado != "Confirmada" &&
                cita.Estado != "Cancelada" &&
                cita.Estado != "Pendiente")
            {
                return BadRequest(new
                {
                    mensaje = "El estado debe ser Confirmada, Cancelada o Pendiente."
                });
            }

            bool agregado = citaService.AgregarCita(cita);

            if (!agregado)
            {
                return BadRequest(new
                {
                    mensaje = "No se pudo registrar la cita. Verifique el paciente, médico y disponibilidad."
                });
            }

            return CreatedAtAction(
                nameof(GetPorId),
                new { id = cita.Id },
                cita
            );
        }

        // PUT: api/Cita/1
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Cita cita)
        {
            if (cita.Estado != null &&
                cita.Estado != "Confirmada" &&
                cita.Estado != "Cancelada" &&
                cita.Estado != "Pendiente")
            {
                return BadRequest(new
                {
                    mensaje = "El estado debe ser Confirmada, Cancelada o Pendiente."
                });
            }

            bool actualizado =
                citaService.ActualizarCita(id, cita);

            if (!actualizado)
            {
                if (citaService.BuscarCita(id) == null)
                {
                    return NotFound(new
                    {
                        mensaje = "Cita médica no encontrada."
                    });
                }

                return BadRequest(new
                {
                    mensaje = "No se pudo actualizar la cita. Verifique los datos y la disponibilidad."
                });
            }

            return Ok(new
            {
                mensaje = "Cita médica actualizada correctamente."
            });
        }

        // DELETE: api/Cita/1
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            bool eliminado = citaService.EliminarCita(id);

            if (!eliminado)
            {
                return NotFound(new
                {
                    mensaje = "Cita médica no encontrada."
                });
            }

            return Ok(new
            {
                mensaje = "Cita médica eliminada correctamente."
            });
        }
    }
}