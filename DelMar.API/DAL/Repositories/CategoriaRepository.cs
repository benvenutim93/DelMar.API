using DelMar.API.DAL.Interfaces;
using DelMar.API.Models;

namespace DelMar.API.DAL.Repositories
{
    public class CategoriaRepository : GenericRepository<Categoria>, ICategoriaRepository
    {
        public CategoriaRepository(DelMarContext context) : base(context)
        {
        }
    }
}
