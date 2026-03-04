namespace PeliculasAPI.Servicios
{
    public class AlmacenadorArchivosLocal : IAlmacenadorArchivos
    {
        private readonly IWebHostEnvironment env;
        private readonly IHttpContextAccessor httpContextAccessor;

        public AlmacenadorArchivosLocal(IWebHostEnvironment env, IHttpContextAccessor httpContextAccessor)
        {
            this.env = env;
            this.httpContextAccessor = httpContextAccessor;
        }
        public async Task<string> Almacenar(string contenedor, IFormFile archivo)
        {
            var extension = Path.GetExtension(archivo.FileName);
            var nombreArchivo = $"{Guid.NewGuid()}{extension}";
            var folder = Path.Combine(env.WebRootPath, contenedor);
           
            if(!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            string ruta = Path.Combine(folder, nombreArchivo);
            using (var ms = new MemoryStream())
            {
                await archivo.CopyToAsync(ms);
                var contenido = ms.ToArray();
                File.WriteAllBytes(ruta, contenido);
            }

            var request = httpContextAccessor.HttpContext!.Request!;
            // Construir host/puerto y forzar "localhost" cuando el host sea 127.0.0.1
            var host = request.Host.Host;
            var port = request.Host.Port.HasValue ? $":{request.Host.Port.Value}" : string.Empty;

            if (host == "127.0.0.1")
            {
                host = "localhost";
            }

            var url = $"{request.Scheme}://{host}{port}";
            var urlArchivo = $"{url}/{contenedor}/{nombreArchivo}";
            return urlArchivo;
        }

        public Task Borrar(string? ruta, string contenedor)
        {
            if(string.IsNullOrWhiteSpace(ruta))
            {
                return Task.CompletedTask;
            }

            var nombreArchivo = Path.GetFileName(ruta);
            var directorioArchivo = Path.Combine(env.WebRootPath, contenedor, nombreArchivo);

            if(File.Exists(directorioArchivo))
            {
                File.Delete(directorioArchivo);
            }

            return Task.CompletedTask;
        }

        public async Task<string> Editar(string? ruta, string contenedor, IFormFile archivo)
        {
            // Si existe una ruta previa, borrar el archivo antiguo
            if (!string.IsNullOrWhiteSpace(ruta))
            {
                await Borrar(ruta, contenedor);
            }

            // Almacenar el nuevo archivo y devolver su URL
            return await Almacenar(contenedor, archivo);
        }
    }
}
