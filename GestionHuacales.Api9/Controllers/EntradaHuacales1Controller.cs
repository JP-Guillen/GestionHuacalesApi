using GestionHuacales.Api9.DTO;
using GestionHuacales.Api9.Models;
using GestionHuacales.Api9.Services;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace GestionHuacales.Api9.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EntradaHuacalesController(RegistroServices entradaHuacalesServices) : ControllerBase
{
    // GET: api/<EntradaHuacalesController>
    [HttpGet]
    public async Task<EntradaHuacalesDto[]> Get()
    {
        return await entradaHuacalesServices.Listar(h => true);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<EntradaHuacalesDto>> Get(int id)
    {
        var entrada = await entradaHuacalesServices.Buscar(id);

        if (entrada == null)
            return NotFound();

        var dto = new EntradaHuacalesDto
        {
            NombreCliente = entrada.NombreCliente,
            Huacales = entrada.EntradasHuacalesDetalles
                .Select(d => new EntradasHuacalesDetalleDTO
                {
                    TipoId = d.TipoId,
                    Cantidad = d.Cantidad,
                    Precio = d.Precio
                })
                .ToArray()
        };

        return dto;
    }


    // POST api/<EntradaHuacalesController>
    [HttpPost]
    public async Task Post([FromBody] EntradaHuacalesDto entradaHuacales)
    {
        var huacales = new EntradasHuacales
        {
            fecha = DateTime.Now,
            NombreCliente = entradaHuacales.NombreCliente,
            EntradasHuacalesDetalles = entradaHuacales.Huacales.Select(h => new EntradasHuacalesDetalle
            {
               TipoId = h.TipoId,
                Cantidad = h.Cantidad,
                Precio = h.Precio
            }).ToArray()
        };
        await entradaHuacalesServices.Guardar(huacales);
    }

    // PUT api/<EntradaHuacalesController>/5
    [HttpPut("{id}")]
    public async Task Put(int id, [FromBody] EntradaHuacalesDto entradaHuacales)
    {
        var huacales = new EntradasHuacales
        {
            IdEntrada = id,
            fecha = DateTime.Now,
            NombreCliente = entradaHuacales.NombreCliente,
            EntradasHuacalesDetalles = entradaHuacales.Huacales.Select(h => new EntradasHuacalesDetalle
            {
                TipoId = h.TipoId,
                Cantidad = h.Cantidad,
                Precio = h.Precio
            }).ToArray()
        };

        await entradaHuacalesServices.Modificar(huacales);
    }

    // DELETE api/<EntradaHuacalesController>/5
    [HttpDelete("{id}")]
    public async Task Delete(int id)
    {
        await entradaHuacalesServices.Eliminar(id);
    }
}
