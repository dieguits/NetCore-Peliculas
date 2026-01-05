using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore;
using PeliculasApi.DTOs;
using PeliculasApi.Entidades;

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

        //[HttpGet]
        //[Route("/GetSome")]
        //public string GetSomething()
        //{
        //    return "Its working fine";
        //}

        [HttpGet]
        [OutputCache(Tags = [cacheTag])]
        public async Task<List<GenderDTO>> Get()
        {
            return await context.Genders.ProjectTo<GenderDTO>(_mapper.ConfigurationProvider).ToListAsync();
        }

        [HttpGet("{id:int}", Name = "GetGenderById")]
        [OutputCache(Tags = [cacheTag])]
        public async Task<ActionResult<GenderDTO>> Get(int id)
        {
            var gender = await context.Genders.SingleOrDefaultAsync(gen => gen.Id == id);

            return gender == null ? NotFound() : Ok(gender);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] GenderCreationDTO genderCreation)
        {
            try
            {
                var gender = _mapper.Map<Gender>(genderCreation);
                context.Add(gender);
                await context.SaveChangesAsync();
                return CreatedAtRoute("GetGenderById", new { id = gender.Id }, gender);

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        public void Put()
        {
            throw new NotImplementedException();
        }

        [HttpDelete]
        public void Delete()
        {
            throw new NotImplementedException();
        }
    }
}
