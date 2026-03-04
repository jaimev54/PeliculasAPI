using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PeliculasAPI.Utilidades;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Collections.Generic;

namespace PeliculasAPI.DTOs
{
    public class PeliculaCreacionDTO
    {
        [Required]
        [StringLength(300)]
        public required string Titulo { get; set; }
        public string? Trailer { get; set; }
        public DateTime FechaLanzamiento { get; set; }

        public IFormFile? Poster { get; set; }

        [ModelBinder(BinderType = typeof(PeliculasAPI.Utilidades.TypeBinder))]
        public List<int>? GenerosIds { get; set; }

        [ModelBinder(BinderType = typeof(PeliculasAPI.Utilidades.TypeBinder))]
        public List<int>? CinesIds { get; set; }

        [ModelBinder(BinderType = typeof(PeliculasAPI.Utilidades.TypeBinder))]
        public List<ActorPeliculaCreacionDTO>? Actores { get; set; }
    }
}
