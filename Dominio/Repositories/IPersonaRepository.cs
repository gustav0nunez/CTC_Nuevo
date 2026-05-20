using Dominio.Entities;

namespace Dominio.Repositories
{
    public interface IPersonaRepository
    {
        Task<Persona> Guardar(Persona p);
        Task<Persona> Modificar(Persona p);
        Task<Persona> Eliminar(int id);
        Task<Persona> ObtenerPorId(int id);
        Task<List<Persona>> ObtenerTodos();
    }
}
