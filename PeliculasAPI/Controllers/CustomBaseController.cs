using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore;
using PeliculasAPI.DTOs;
using PeliculasAPI.Entidades;
using PeliculasAPI.Utilidades;
using System.Linq.Expressions;

namespace PeliculasAPI.Controllers
{
    public class CustomBaseController : ControllerBase
    {
        private readonly ApplicationDbContext context;
        private readonly IMapper mapper;
        private readonly string cacheTag;

        // Agrega el campo privado para outputCacheStore
        private readonly IOutputCacheStore outputCacheStore;

        // Modifica el constructor para asignar outputCacheStore
        public CustomBaseController(ApplicationDbContext context, IMapper mapper, IOutputCacheStore outputCacheStore,
            string cacheTag)
        {
            this.context = context;
            this.mapper = mapper;
            this.outputCacheStore = outputCacheStore; // Asignación correcta
            this.cacheTag = cacheTag;
        }

        protected async Task<List<TDTO>> Get<TEntidad, TDTO>(PaginacionDTO paginacion,
            Expression<Func<TEntidad, object>> ordenarPor)
            where TEntidad : class
        {
            var queryable = context.Set<TEntidad>().AsQueryable();
            await HttpContext.InsertarParametrosPaginacionEnCabecera(queryable);
            return await queryable.OrderBy(ordenarPor).Paginar(paginacion).ProjectTo<TDTO>(mapper.ConfigurationProvider).ToListAsync();

        }

        protected async Task<ActionResult<TDTO>> Get<TEntidad, TDTO>(int id)
            where TEntidad : class, Iid
            where TDTO : Iid
        {
            var entidad = await context.Set<TEntidad>()
                .ProjectTo<TDTO>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (entidad is null)
            {
                return NotFound();
            }
            return entidad;
        }

        protected async Task<IActionResult> Post<TEntidad, TCreacionDTO, TDTO>(TCreacionDTO creacionDTO, string rutaNombre)
            where TEntidad : class, Iid

        {
            var entidad = mapper.Map<TEntidad>(creacionDTO);
            context.Add(entidad);
            await context.SaveChangesAsync();
            await outputCacheStore.EvictByTagAsync(cacheTag, default);
            var dto = mapper.Map<TDTO>(entidad);
            return CreatedAtRoute(rutaNombre, new { id = entidad.Id }, dto);
        }

        protected async Task<IActionResult> Put<TEntidad, TCreacionDTO>(int id, TCreacionDTO creacionDTO)
            where TEntidad : class, Iid
        {
            var entidad = await context.Set<TEntidad>().FirstOrDefaultAsync(e => e.Id == id);
            if (entidad is null)
            {
                return NotFound();
            }

            // Mapeamos el DTO sobre la entidad ya rastreada para evitar dos instancias con la misma key.
            mapper.Map(creacionDTO, entidad);
            entidad.Id = id; // por seguridad; normalmente no es necesario si el mapper no sobrescribe Id

            // Opcional: marcar como Modified para forzar la actualización
            context.Entry(entidad).State = EntityState.Modified;

            await context.SaveChangesAsync();
            await outputCacheStore.EvictByTagAsync(cacheTag, default);
            return NoContent();
        }

        protected async Task<IActionResult> Delete<TEntidad>(int id)
            where TEntidad : class, Iid
        {
            var registrosBorrados = await context.Set<TEntidad>()
                .Where(e => e.Id == id)
                .ExecuteDeleteAsync();
            if (registrosBorrados == 0)
            {
                return NotFound();
            }
            await outputCacheStore.EvictByTagAsync(cacheTag, default);
            return NoContent();
        }
    }
}
