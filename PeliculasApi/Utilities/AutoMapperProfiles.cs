using AutoMapper;
using PeliculasApi.DTOs;
using PeliculasApi.Entidades;

namespace PeliculasApi.Utilities
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<GenderCreationDTO, Gender>();
            CreateMap<Gender, GenderDTO>();
            //ConfigMapGender();
        }
    }
}
