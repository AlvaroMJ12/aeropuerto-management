namespace Aeropuerto.Application.DTOs;

public class VueloResponseDtos
{
    public int Id {get; set;}
    public string NumeroVuelo {get; set;} = string.Empty;
    public DateTime HoraSalida { get; set; }
    public DateTime HoraLlegada { get; set; }
    public string Estado { get; set; } = string.Empty;
    public string AeropuertoOrigenNombre { get; set; } = string.Empty;
    public string AeropuertoDestinoNombre { get; set; } = string.Empty;
}