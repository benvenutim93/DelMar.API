using AutoMapper;
using DelMar.API.DAL.Interfaces;
using DelMar.API.DTOs;
using DelMar.API.Models;
using DelMar.API.Services.Interfaces;
using DelMar.API.Validadores.Interfaces;

namespace DelMar.API.Services
{
    public class ArticuloService : IArticuloService
    {
        private readonly IDelMarUOW _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IArticuloValidador _validador;
        public ArticuloService(IDelMarUOW unitOfWork, IMapper mapper, IArticuloValidador validador)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _validador = validador;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var articulo = await _unitOfWork.Articulos.GetByIdAsync(id);

            if (articulo != null)
            {
                await _unitOfWork.Articulos.DeleteAsync(id);
            }
            return await _unitOfWork.SaveAsync() > 0;
        }

        public async Task<List<ArticuloDTO>> GetAllAsync()
        {
            var articulos = await _unitOfWork.Articulos.GetAllAsync();
            return _mapper.Map<List<ArticuloDTO>>(articulos);
        }

        public Task<ArticuloDTO> GetByIdAsync(int id)
        {
            var articulo = _unitOfWork.Articulos.GetByIdAsync(id);
            return Task.FromResult(_mapper.Map<ArticuloDTO>(articulo));
        }

        public async Task<bool> InsertAsync(ArticuloDTO articuloDTO)
        {
            var articulo = _mapper.Map<Articulo>(articuloDTO);
            await _unitOfWork.Articulos.InsertAsync(articulo);
            return await _unitOfWork.SaveAsync() > 0;
        }

        public async Task<bool> UpdateAsync(ArticuloDTO articuloDTO)
        {
            var articulo = _mapper.Map<Articulo>(articuloDTO);
            _unitOfWork.Articulos.Update(articulo);
            return await _unitOfWork.SaveAsync() > 0;
        }
    }
}
