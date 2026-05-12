using Microsoft.EntityFrameworkCore;
using System;
using CTC.Sitio.Models;




namespace CTC.Sitio.Data
   
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Vehiculo> Vehiculos { get; set; }

        public DbSet<Persona> Personas { get; set; }
    }
}
