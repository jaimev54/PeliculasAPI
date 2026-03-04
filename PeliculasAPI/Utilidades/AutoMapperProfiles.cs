using AutoMapper;
using NetTopologySuite.Geometries;
using PeliculasAPI.DTOs;
using PeliculasAPI.Entidades;

namespace PeliculasAPI.Utilidades
{
    public class AutoMapperProfiles: Profile
    {

        public AutoMapperProfiles(GeometryFactory geometryFactory) {
            ConfigurarMapeoGeneros();
            ConfigurarMapeoActores();
            ConfigurarMapeoCines(geometryFactory);
            ConfigurarMapeoPeliculas();
        }

        private void ConfigurarMapeoPeliculas()
        {
            CreateMap<PeliculaCreacionDTO, Pelicula>()
                .ForMember(x => x.Poster, opciones => opciones.Ignore())
                .ForMember(x => x.PeliculaGeneros, dto => dto.MapFrom(p => p.GenerosIds!.Select(id => new PeliculaGenero { GeneroId = id })))
                .ForMember(x => x.PeliculaCine, dto => dto.MapFrom(p => p.CinesIds!.Select(id => new PeliculaCine { CineId = id })))
                .ForMember(x => x.PeliculaActor, dto => dto.MapFrom(p => p.Actores == null ? new List<PeliculaActor>() : p.Actores.Select(a => new PeliculaActor { ActorId = a.Id, Personaje = a.Personaje })));

            CreateMap<Pelicula, PeliculaDTO>();
            CreateMap<Pelicula, PeliculaDetallesDTO>()
                    .ForMember(x => x.Generos, opciones => opciones.MapFrom(p => p.PeliculaGeneros))
                    .ForMember(x => x.Cines, opciones => opciones.MapFrom(p => p.PeliculaCine))
                    .ForMember(x => x.Actores, opciones => opciones.MapFrom(p => p.PeliculaActor));


            CreateMap<PeliculaGenero, GeneroDTO>()
                .ForMember(x => x.Id, opciones => opciones.MapFrom(p => p.GeneroId))
                .ForMember(x => x.Nombre, opciones => opciones.MapFrom(p => p.Genero.Nombre));

            CreateMap<PeliculaCine, CineDTO>()
                .ForMember(x => x.Id, opciones => opciones.MapFrom(p => p.CineId))
                .ForMember(x => x.Nombre, opciones => opciones.MapFrom(p => p.Cine.Nombre))
                .ForMember(x => x.Latitud, opciones => opciones.MapFrom(p => p.Cine.Ubicacion.Y))
                .ForMember(x => x.Longitud, opciones => opciones.MapFrom(p => p.Cine.Ubicacion.X));

            CreateMap<PeliculaActor, PeliculaActorDTO>()
                .ForMember(x => x.Id, opciones => opciones.MapFrom(p => p.ActorId))
                .ForMember(x => x.Nombre, opciones => opciones.MapFrom(p => p.Actor.Nombre))
                .ForMember(x => x.Foto, opciones => opciones.MapFrom(p => p.Actor.Foto));
        }

        private void ConfigurarMapeoActores()
        {
            CreateMap<ActorCreacionDTO, Actor>()
                .ForMember(actor => actor.Foto, opciones => opciones.Ignore());

            CreateMap<Actor, ActorDTO>();

            // Añadido: mapeo directo Actor -> PeliculaActorDTO para soportar ProjectTo sobre context.Actores
            CreateMap<Actor, PeliculaActorDTO>()
                .ForMember(dest => dest.Personaje, opt => opt.Ignore());
        }

        private void ConfigurarMapeoCines(GeometryFactory geometryFactory)
        {
            CreateMap<Cine, CineDTO>()
                .ForMember(x => x.Latitud, cine => cine.MapFrom(p => p.Ubicacion.Y))
                .ForMember(x => x.Longitud, cine => cine.MapFrom(p => p.Ubicacion.X));

            CreateMap<CineCreacionDTO, Cine>()
                .ForMember(x => x.Ubicacion, cine => cine.MapFrom(p => geometryFactory.CreatePoint(new Coordinate(p.Longitud, p.Latitud))));
        }

        private void ConfigurarMapeoGeneros()
        {
            CreateMap<generoCreacionDTO, Genero>();
            CreateMap<Genero, GeneroDTO>();
        }   
    }
}
