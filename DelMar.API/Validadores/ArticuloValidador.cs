using DelMar.API.DTOs;
using DelMar.API.Validadores.Interfaces;

namespace DelMar.API.Validadores
{
    public class ArticuloValidador : IArticuloValidador
    {
        public bool Validar(ArticuloDTO model)
        {
            if(model == null || string.IsNullOrEmpty(model.Nombre) || string.IsNullOrEmpty( model.NombreLista) 
                || model.PrecioCosto <= 0 || model.IdCategoria <= 0 || model.IdProveedor <= 0)
                return false;
            return true;
        }
    }
}
