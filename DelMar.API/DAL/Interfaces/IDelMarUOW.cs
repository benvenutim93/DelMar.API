using DelMar.API.DAL.Repositories;
using DelMar.API.Models;

namespace DelMar.API.DAL.Interfaces
{
    public interface IDelMarUOW : IDisposable
    {
        ArticuloRepository Articulos { get; }
        CategoriaRepository Categorias { get; }
        ProveedorRepository Proveedores { get; }
        Task<int> SaveAsync();
    }
}
