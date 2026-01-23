using AutoMapper;
using PeliculasApi.DTOs;
using PeliculasApi.Entidades;

namespace PeliculasApi.Utilities
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            ConfigMapperGenders();
            ConfigMapperActors();
        }

        private void ConfigMapperActors()
        {
            CreateMap<ActorCreationDTO, Actor>()
                .ForMember(x => x.Picture, options => options.Ignore());
        }

        private void ConfigMapperGenders()
        {
            CreateMap<GenderCreationDTO, Gender>();
            CreateMap<Gender, GenderDTO>();
        }
    }
}
