using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore;
using PeliculasApi.DTOs;
using PeliculasApi.Entidades;
using PeliculasApi.Utilities;
using System.Threading.Tasks;

namespace PeliculasApi.Controllers
{
    [Route("api/genders")]
    [ApiController]
    public class GendersController : ControllerBase
    {

        private readonly IOutputCacheStore outputCacheStore;
        private readonly IConfiguration configuration;
        private readonly ApplicationDBContext context;
        private readonly IMapper _mapper;
        private const string cacheTag = "genders";


        public GendersController(
            IOutputCacheStore outputCacheStore,
            IConfiguration configuration,
            ApplicationDBContext context
            , IMapper mapper
            )
        {
            this.outputCacheStore = outputCacheStore;
            this.configuration = configuration;
            this.context = context;
            this._mapper = mapper;
        }

        [HttpGet]
        [OutputCache(Tags = [cacheTag])]
        public async Task<List<GenderDTO>> Get([FromQuery] PaginationDTO pagination)
        {
            var queryable = context.Genders;
            await HttpContext.InsertParametersPaginationHeader(queryable);

            return await queryable
                .OrderBy(g => g.Name)
                .Paginate(pagination)
                .ProjectTo<GenderDTO>(_mapper.ConfigurationProvider).ToListAsync();
        }

        [HttpGet("{id:int}", Name = "GetGenderById")]
        [OutputCache(Tags = [cacheTag])]
        public async Task<ActionResult<GenderDTO>> Get(int id)
        {
            var gender = await context.Genders
                .ProjectTo<GenderDTO>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(gen => gen.Id == id);

            if(gender is null)
            {
                return NotFound();
            }

            return Ok(gender);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] GenderCreationDTO genderCreation)
        {
            try
            {
                var gender = _mapper.Map<Gender>(genderCreation);
                context.Add(gender);
                await context.SaveChangesAsync();
                await outputCacheStore.EvictByTagAsync(cacheTag, default);
                return CreatedAtRoute("GetGenderById", new { id = gender.Id }, gender);

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Put(int id, [FromBody] GenderCreationDTO genderCreationDTO)
        {
            var genderExist = await context.Genders.AnyAsync(g => g.Id == id);

            if (!genderExist)
            {
                return NotFound();
            }

            var gender = _mapper.Map<Gender>(genderCreationDTO);
            gender.Id = id;

            context.Update(gender);
            await context.SaveChangesAsync();
            await outputCacheStore.EvictByTagAsync(cacheTag, default);

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deletedGenders = await context.Genders.Where(g => g.Id == id).ExecuteDeleteAsync();
        
            if(deletedGenders == 0)
            {
                return NotFound();
            }

            await outputCacheStore.EvictByTagAsync(cacheTag, default);
            return NoContent();
        }
    }
}
