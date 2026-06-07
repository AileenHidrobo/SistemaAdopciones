namespace SistemaAdopciones.Models
{
    public class Refugio
    {
        public int RefugioId { get; set; }

        public string Nombre { get; set; }

        public string Direccion { get; set; }

        public string Telefono { get; set; }

        public string Responsable { get; set; }

        public string Correo { get; set; }

        public ICollection<Seguimiento>? Seguimientos { get; set; }
    }
}