using DelMar.API.DTOs;

namespace DelMar.API.Services.Interfaces
{
    public interface IBaseService<T> where T : class
    {
        Task<List<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        Task<bool> InsertAsync(T articuloDTO);
        Task<bool> UpdateAsync(T articuloDTO);
        Task<bool> DeleteAsync(int id);
    }
}
}
