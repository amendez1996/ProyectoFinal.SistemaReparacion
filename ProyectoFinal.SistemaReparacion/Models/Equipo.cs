namespace ProyectoFinal.SistemaReparaciones.Models
{
    public class Equipo
    {
        public int IdEquipo { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string NumeroSerie { get; set; }
        public string Descripcion { get; set; }
        public int IdUsuario { get; set; }
    }
}