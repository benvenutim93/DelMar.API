using DelMar.API.DAL.Interfaces;
using DelMar.API.Models;

namespace DelMar.API.DAL.Repositories
{
    public class ProveedorRepository : GenericRepository<Proveedore>, IProveedorRepository
    {
        public ProveedorRepository(DelMarContext context) : base(context)
        {
        }
    }
}
