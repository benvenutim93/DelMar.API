using AutoMapper;
using DelMar.API.DTOs;
using DelMar.API.Models;

namespace DelMar.API.Mappings
{
    public class ProveedorMappingProfile : Profile
    {
        public ProveedorMappingProfile() {
            CreateMap<Proveedore, ProveedorDTO>().ReverseMap();
        }
    }
}
