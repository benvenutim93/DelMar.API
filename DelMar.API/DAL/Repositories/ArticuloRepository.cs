using DelMar.API.DAL.Interfaces;
using DelMar.API.Models;
using Microsoft.EntityFrameworkCore;

namespace DelMar.API.DAL.Repositories
{
    public class ArticuloRepository : GenericRepository<Articulo>, IArticuloRepository
    {
        public ArticuloRepository(DelMarContext context) : base(context)
        {
        }

        public async Task<Articulo?> GetById(int id)
        {
           return await _context.Set<Articulo>().FirstOrDefaultAsync(a => a.Id == id);
        }
    }
}
