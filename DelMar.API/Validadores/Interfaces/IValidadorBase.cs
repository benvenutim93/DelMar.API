namespace DelMar.API.Validadores.Interfaces
{
    public interface IValidadorBase<T> where T : class
    {
        bool Validar(T model);
    }
}
