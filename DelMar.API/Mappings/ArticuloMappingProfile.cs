using AutoMapper;
using DelMar.API.DTOs;
using DelMar.API.Models;

namespace DelMar.API.Mappings
{
    public class ArticuloMappingProfile : Profile
    {
        public ArticuloMappingProfile() { 
            CreateMap<Articulo, ArticuloDTO>().ReverseMap();
        }
    }
}
