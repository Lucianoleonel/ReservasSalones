namespace Reservas.Front.Models
{
    public class ReservaDto
    {
        public int Id { get; set; }
        public int SalonId { get; set; }
        public string SalonNombre { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public int ClienteId { get; set; }
        public string NombreCliente { get; set; } = string.Empty;
    }
}