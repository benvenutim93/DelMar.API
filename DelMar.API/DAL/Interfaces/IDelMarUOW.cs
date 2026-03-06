using DelMar.API.DAL.Repositories;
using DelMar.API.Models;

namespace DelMar.API.DAL.Interfaces
{
    public interface IDelMarUOW : IDisposable
    {
        ArticuloRepository Articulos { get; }
        Task<int> SaveAsync();
    }
}
