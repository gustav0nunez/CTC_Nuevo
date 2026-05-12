using System.ComponentModel.DataAnnotations.Schema;

namespace CTC.Sitio.Models
{
    public class Vehiculo
    {
        public int Id { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string Matrícula { get; set; }

        public Persona? Propietario { get; set; }
        
       [ForeignKey("Propietario")]
        public int? PropietarioId { get; set; }
    }
}
