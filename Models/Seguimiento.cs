namespace SistemaAdopciones.Models
{
    public class Seguimiento
    {
        public int SeguimientoId { get; set; }

        public DateTime FechaVisita { get; set; }

        public string Observacion { get; set; }

        public string EstadoMascota { get; set; }

        public int RefugioId { get; set; }

        public string Recomendacion { get; set; }

        public Refugio? Refugio { get; set; }
    }
}