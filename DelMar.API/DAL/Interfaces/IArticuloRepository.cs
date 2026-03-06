using DelMar.API.Models;

namespace DelMar.API.DAL.Interfaces
{
    public interface IArticuloRepository : IGenericRepository<Articulo>
    {
        Task<Articulo?> GetById(int id);
    }
}
