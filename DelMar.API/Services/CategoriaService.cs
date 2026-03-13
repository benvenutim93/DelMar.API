using AutoMapper;
using DelMar.API.DAL.Interfaces;
using DelMar.API.DTOs;
using DelMar.API.Models;
using DelMar.API.Services.Interfaces;

namespace DelMar.API.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly IDelMarUOW _unitOfWork;
        private readonly IMapper _mapper;

        public CategoriaService(IDelMarUOW unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var categoria = await _unitOfWork.Categorias.GetByIdAsync(id);

            if (categoria != null)
            {
                await _unitOfWork.Categorias.DeleteAsync(id);
            }
            return await _unitOfWork.SaveAsync() > 0;
        }

        public async Task<List<ProveedorDTO>> GetAllAsync()
        {
            var categorias = await _unitOfWork.Categorias.GetAllAsync();
            return _mapper.Map<List<ProveedorDTO>>(categorias);
        }

        public Task<ProveedorDTO> GetByIdAsync(int id)
        {
            var categoria = _unitOfWork.Categorias.GetByIdAsync(id);
            return Task.FromResult(_mapper.Map<ProveedorDTO>(categoria));
        }

        public async Task<bool> InsertAsync(ProveedorDTO model)
        {
            var categoria = _mapper.Map<Categoria>(model);
            await _unitOfWork.Categorias.InsertAsync(categoria);
            return await _unitOfWork.SaveAsync() > 0;
        }

        public async Task<bool> UpdateAsync(ProveedorDTO model)
        {
            var categoria = _mapper.Map<Categoria>(model);
            _unitOfWork.Categorias.Update(categoria);
            return await _unitOfWork.SaveAsync() > 0;
        }
    }
}
