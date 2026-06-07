using System.ComponentModel.DataAnnotations;

namespace SistemaAdopciones.Models
{
    public class Adoptante
    {
        public int AdoptanteId { get; set; }

        [Required]
        public string Nombres { get; set; }

        public string Cedula { get; set; }

        public string Telefono { get; set; }

        public string Direccion { get; set; }

        public string Correo { get; set; }

        public ICollection<Solicitud>? Solicitudes { get; set; }
    }
}