namespace SistemaAdopciones.Models
{
    public class Solicitud
    {
        public int SolicitudId { get; set; }

        public DateTime FechaSolicitud { get; set; }

        public string Estado { get; set; }

        public int MascotaId { get; set; }

        public int AdoptanteId { get; set; }

        public Mascota? Mascota { get; set; }

        public string Comentario { get; set; }

        public Adoptante? Adoptante { get; set; }
    }
}