using Dominio.Entities;
using Dominio.Repositories;

namespace Dominio.Services
{
    public class PersonaService
    {

        private readonly IPersonaRepository personaRepository;

        public PersonaService(IPersonaRepository repository)
        {
            personaRepository = repository;
        }
        public async Task<Persona> AgregarPersona(Persona persona)
        {
            return await personaRepository.Guardar(persona);
        }
        public async Task<Persona> ModificarPersona(Persona persona)
        {
            return await personaRepository.Guardar(persona);
        }
        public async Task<Persona> EliminarPersona(int id)
        {
            return await personaRepository.Eliminar(id);
        }
        public async Task<Persona> ObtenerPersona(int id)
        {
            return await personaRepository.ObtenerPorId(id);
        }
        public async Task<List<Persona>> ObtenerPersonas()
        {
            return await personaRepository.ObtenerTodos();
        }
    }
}
