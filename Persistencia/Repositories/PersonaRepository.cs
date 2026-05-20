using Dominio.Entities;
using Dominio.Repositories;
using Microsoft.EntityFrameworkCore;
using Persistencia.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Persistencia.Repositories
{
    public class PersonaRepository : IPersonaRepository
    {
        private readonly AppDbContext dbContext;

        public PersonaRepository(AppDbContext context)
        {
            dbContext = context;
        }

        public async Task<Persona> Eliminar(int id)
        {
            var persona = await dbContext.Personas.FindAsync(id);

            if (persona != null)
            {
                dbContext.Personas.Remove(persona);
                await dbContext.SaveChangesAsync();
            }

            return persona;
        }

        public async Task<Persona> Guardar(Persona p)
        {
            dbContext.Personas.Add(p);
            await dbContext.SaveChangesAsync();
            return p;
        }

        public async Task<Persona> Modificar(Persona p)
        {
            dbContext.Entry(p).State = EntityState.Modified;
            await dbContext.SaveChangesAsync();
            return p;
        }

        public async Task<Persona> ObtenerPorId(int id)
        {
            return await dbContext.Personas.FindAsync(id);
        }

        public async Task<List<Persona>> ObtenerTodos()
        {
            return await dbContext.Personas.ToListAsync();
        }
    }
}