using PeliculasAPI.Entidades;

namespace PeliculasAPI.DTOs
{
    public class ActorDTO: Iid
    {
        public int Id { get; set; }
        public required string Nombre { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string? Foto { get; set; }
    }
}
