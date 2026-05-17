using System.ComponentModel.DataAnnotations;

namespace ReservaDeSalaAPI.Models
{
    public class Sala
    {
        public int Id { get; set; }

        [Required]
        public string Nome { get; set; }

        [Range(1, 1000)]
        public int Capacidade { get; set; }

        public string? Descricao { get; set; }

        public ICollection<Reserva>? Reservas { get; set; }
    }
}