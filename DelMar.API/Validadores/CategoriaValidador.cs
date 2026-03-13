using DelMar.API.DTOs;
using DelMar.API.Validadores.Interfaces;

namespace DelMar.API.Validadores
{
    public class CategoriaValidador : ICategoriaValidador
    {
        public bool Validar(ProveedorDTO model)
        {
            if (model == null || string.IsNullOrEmpty(model.Nombre))
                return false;
            return true;
        }
    }
}
