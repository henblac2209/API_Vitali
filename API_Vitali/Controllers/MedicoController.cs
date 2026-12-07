using API_Vitali.Modelo;
using API_Vitali.Servicios;
using Microsoft.AspNetCore.Mvc;
using API_Vitali.Autenticacion;

namespace API_Vitali.Controllers
{
    [BasicAuthentication]
    [Route("api/[controller]")]
    [ApiController]
    public class MedicoController : ControllerBase
    {
        private readonly MedicoService medicoService;

        public MedicoController(MedicoService service)
        {
            medicoService = service;
        }

        // GET: api/Medico
        [HttpGet]
        public ActionResult<List<Medico>> Get()
        {
            return Ok(medicoService.GetMedicos());
        }

        // GET: api/Medico/1
        [HttpGet("{id}")]
        public ActionResult<Medico> GetPorId(int id)
        {
            Medico? medico = medicoService.BuscarMedico(id);

            if (medico == null)
            {
                return NotFound(new
                {
                    mensaje = "Médico no encontrado."
                });
            }

            return Ok(medico);
        }

        // POST: api/Medico
        [HttpPost]
        public IActionResult Post([FromBody] Medico medico)
        {
            if (string.IsNullOrWhiteSpace(medico.Nombre) ||
                string.IsNullOrWhiteSpace(medico.CedulaProfesional))
            {
                return BadRequest(new
                {
                    mensaje = "El nombre y la cédula profesional son obligatorios."
                });
            }

            if (medico.Estado != "Activo" &&
                medico.Estado != "Inactivo")
            {
                return BadRequest(new
                {
                    mensaje = "El estado debe ser Activo o Inactivo."
                });
            }

            bool agregado = medicoService.AgregarMedico(medico);

            if (!agregado)
            {
                return Conflict(new
                {
                    mensaje = "Ya existe un médico con esa cédula profesional."
                });
            }

            return CreatedAtAction(
                nameof(GetPorId),
                new { id = medico.Id },
                medico
            );
        }

        // PUT: api/Medico/1
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Medico medico)
        {
            if (medico.Estado != null &&
                medico.Estado != "Activo" &&
                medico.Estado != "Inactivo")
            {
                return BadRequest(new
                {
                    mensaje = "El estado debe ser Activo o Inactivo."
                });
            }

            if (medico.CedulaProfesional != null &&
                medicoService.GetMedicos().Any(m =>
                    m.Id != id &&
                    m.CedulaProfesional == medico.CedulaProfesional))
            {
                return Conflict(new
                {
                    mensaje = "La cédula profesional ya pertenece a otro médico."
                });
            }

            bool actualizado =
                medicoService.ActualizarMedico(id, medico);

            if (!actualizado)
            {
                return NotFound(new
                {
                    mensaje = "Médico no encontrado."
                });
            }

            return Ok(new
            {
                mensaje = "Médico actualizado correctamente."
            });
        }
    }
}