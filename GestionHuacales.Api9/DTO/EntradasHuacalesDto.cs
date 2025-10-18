namespace GestionHuacales.Api9.DTO;

public class EntradaHuacalesDto
{
    public string NombreCliente { get; set; }
    public EntradasHuacalesDetalleDTO[] Huacales { get; set; } = [];
}
