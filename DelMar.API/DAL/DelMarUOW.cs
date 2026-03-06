using DelMar.API.DAL.Interfaces;
using DelMar.API.DAL.Repositories;
using DelMar.API.Models;

namespace DelMar.API.DAL
{
    public class DelMarUOW : IDelMarUOW
    {
        private readonly DelMarContext _context;
        private ArticuloRepository _articulos;

        public ArticuloRepository Articulos => _articulos ??= new ArticuloRepository(_context);

        public DelMarUOW(DelMarContext context) => _context = context;

        public async Task<int> SaveAsync() => await _context.SaveChangesAsync();

        public void Dispose() => _context.Dispose();
    }
}
