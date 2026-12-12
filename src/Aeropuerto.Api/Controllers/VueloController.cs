using Microsoft.AspNetCore.Mvc;
using Aeropuerto.Application.Interfaces;
using Aeropuerto.Application.DTOs;
using Aeropuerto.Domain;

namespace Aeropuerto.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VueloController : ControllerBase
{
    private readonly IVueloRepository _vueloRepository;

    public VueloController(IVueloRepository vueloRepository)
    {
        _vueloRepository = vueloRepository;
    }

    [HttpGet]
    public async Task<ActionResult<List<VueloResponseDtos>>> GetAll()
    {
        var vuelos = await _vueloRepository.GetAllAsync();

        var dtos = vuelos.Select(v => new VueloResponseDtos
        {
            Id = v.Id,
            NumeroVuelo = v.NumeroVuelo,
            HoraSalida = v.HoraSalida,
            HoraLlegada = v.HoraLlegada,
            Estado = v.Estado.ToString(),
            AeropuertoOrigenNombre = v.AeropuertoOrigen.Nombre,
            AeropuertoDestinoNombre = v.AeropuertoDestino.Nombre
        }).ToList();

        return Ok(dtos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<VueloResponseDtos>> GetById(int id)
    {
        var vuelo = await _vueloRepository.GetVueloAsync(id);

        if (vuelo == null)
        {
            return NotFound();
        }

        var dto = new VueloResponseDtos
        {
            Id = vuelo.Id,
            NumeroVuelo = vuelo.NumeroVuelo,
            HoraSalida = vuelo.HoraSalida,
            HoraLlegada = vuelo.HoraLlegada,
            Estado = vuelo.Estado.ToString(),
            AeropuertoOrigenNombre = vuelo.AeropuertoOrigen.Nombre,
            AeropuertoDestinoNombre = vuelo.AeropuertoDestino.Nombre
        };

        return Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<VueloResponseDtos>> Create(CrearVueloDto dto)
    {
        var vuelo = new Vuelo
        {
            NumeroVuelo = dto.NumeroVuelo,
            HoraSalida = dto.HoraSalida,
            HoraLlegada = dto.HoraLlegada,
            AeropuertoOrigenId = dto.AeropuertoOrigenId,
            AeropuertoDestinoId = dto.AeropuertoDestinoId
        };

        await _vueloRepository.AddAsync(vuelo);
        await _vueloRepository.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = vuelo.Id }, vuelo);
    }
}