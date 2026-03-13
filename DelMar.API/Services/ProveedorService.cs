using AutoMapper;
using DelMar.API.DAL.Interfaces;
using DelMar.API.DTOs;
using DelMar.API.Models;
using DelMar.API.Services.Interfaces;

namespace DelMar.API.Services
{
    public class ProveedorService : IProveedorService
    {
        private readonly IDelMarUOW _unitOfWork;
        private readonly IMapper _mapper;
        public ProveedorService(IDelMarUOW unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var proveedor = await _unitOfWork.Proveedores.GetByIdAsync(id);

            if (proveedor != null)
            {
                await _unitOfWork.Proveedores.DeleteAsync(id);
            }
            return await _unitOfWork.SaveAsync() > 0;
        }

        public async Task<List<ProveedorDTO>> GetAllAsync()
        {
            var proveedores = await _unitOfWork.Proveedores.GetAllAsync();
            return _mapper.Map<List<ProveedorDTO>>(proveedores);
        }

        public Task<ProveedorDTO> GetByIdAsync(int id)
        {
            var proveedor = _unitOfWork.Proveedores.GetByIdAsync(id);
            return Task.FromResult(_mapper.Map<ProveedorDTO>(proveedor));
        }

        public async Task<bool> InsertAsync(ProveedorDTO model)
        {
            var proveedor = _mapper.Map<Proveedore>(model);
            await _unitOfWork.Proveedores.InsertAsync(proveedor);
            return await _unitOfWork.SaveAsync() > 0;
        }

        public async Task<bool> UpdateAsync(ProveedorDTO model)
        {
            var proveedor = _mapper.Map<Proveedore>(model);
            _unitOfWork.Proveedores.Update(proveedor);
            return await _unitOfWork.SaveAsync() > 0;
        }
    }
}
