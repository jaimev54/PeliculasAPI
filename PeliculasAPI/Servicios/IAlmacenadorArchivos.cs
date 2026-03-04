namespace PeliculasAPI.Servicios
{
    public interface IAlmacenadorArchivos
    {

     
            Task<string> Almacenar(string contenedor, IFormFile archivo);
            Task Borrar(string? ruta, string contenedor);
            Task<string> Editar(string? ruta, string contenedor, IFormFile archivo);
        
    }

}
