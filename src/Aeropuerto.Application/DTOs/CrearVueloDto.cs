namespace Aeropuerto.Application.DTOs;

public class CrearBueloDto
{
    public string NumeroVuelo { get; set; } = string.Empty;
    public DateTime HoraSalida { get; set; }
    public DateTime HoraLlegada { get; set; }
    public int AeropuertoOrigenId { get; set; }
    public int AeropuertoDestinoId { get; set; }
}