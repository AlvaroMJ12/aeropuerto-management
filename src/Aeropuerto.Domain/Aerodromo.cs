namespace Aeropuerto.Domain;

public class Aerodromo
{
    public int Id { get; set; }
    public string CodigoIata { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Ciudad { get; set; } = string.Empty;
    public string Pais { get; set; } = string.Empty;
}