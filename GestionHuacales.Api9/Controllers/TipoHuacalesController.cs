using GestionHuacales.Api9.Models;
using GestionHuacales.Api9.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionHuacales.Api9.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TipoHuacalesController : ControllerBase
    {
        private readonly TipoServices _tipoServices;

        // Constructor correcto para inyección de dependencias
        public TipoHuacalesController(TipoServices tipoServices)
        {
            _tipoServices = tipoServices;
        }

        // GET: api/TipoHuacales
        [HttpGet]
        public async Task<List<TiposHuacalesDto>> Get()
        {
            return await _tipoServices.Listar(t => true);
        }

        // GET api/TipoHuacales/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TiposHuacalesDto>> Get(int id)
        {
            var tipo = await _tipoServices.Buscar(id);
            if (tipo == null)
                return NotFound();

            return tipo;
        }

        // POST api/TipoHuacales
        [HttpPost]
        public async Task<ActionResult> Post([FromBody] TiposHuacalesDto tipoDto)
        {
            var tipo = new TiposHuacales
            {
                TipoId = tipoDto.TipoId,
                Descripcion = tipoDto.Descripcion,
                Existencia = tipoDto.Existencia
            };

            await _tipoServices.Insertar(tipo);
            return Ok();
        }

        // PUT api/TipoHuacales/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] TiposHuacalesDto tipoDto)
        {
            var tipo = new TiposHuacales
            {
                TipoId = id,
                Descripcion = tipoDto.Descripcion,
                Existencia = tipoDto.Existencia
            };

            var actualizado = await _tipoServices.Modificar(tipo);
            if (!actualizado)
                return NotFound();

            return Ok();
        }

        // DELETE api/TipoHuacales/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var eliminado = await _tipoServices.Eliminar(id);
            if (!eliminado)
                return NotFound();

            return Ok();
        }
    }
}
