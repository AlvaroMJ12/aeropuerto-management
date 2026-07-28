namespace Aeropuerto.Domain;

public enum EstadoVuelo
{
    Programado,
    Retrasado,
    Cancelado,
    Completado
}
public class Vuelo
{
    public int Id { get; set; }
    public string NumeroVuelo { get; set; } = string.Empty;
    public DateTime HoraSalida { get; set; }
    public DateTime HoraLlegada { get; set; }
    public EstadoVuelo Estado { get; set; } = EstadoVuelo.Programado;

    // Relación con Aeropuerto: clave foránea + propiedad de navegación
    public int AeropuertoOrigenId { get; set; }
    public Aerodromo AeropuertoOrigen { get; set; } = null!;

    public int AeropuertoDestinoId { get; set; }
    public Aerodromo AeropuertoDestino { get; set; } = null!;
}