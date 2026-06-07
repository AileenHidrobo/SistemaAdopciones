using System.ComponentModel.DataAnnotations;

namespace SistemaAdopciones.Models
{
    public class Mascota
    {
        public int MascotaId { get; set; }

        [Required]
        public string Nombre { get; set; }

        public string Especie { get; set; }

        public int Edad { get; set; }

        public string EstadoSalud { get; set; }

        public string Raza { get; set; }

        public ICollection<Solicitud>? Solicitudes { get; set; }
    }
}