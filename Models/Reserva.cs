using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReservaDeSalaAPI.Models
{
    public class Reserva
    {
        public int Id { get; set; }

        [Required]
        public string NomeResponsavel { get; set; }

        [Required]
        public int SalaId { get; set; }

        [ForeignKey("SalaId")]
        public Sala Sala { get; set; }

        [Required]
        public DateTime Data { get; set; }

        [Required]
        public TimeSpan HoraInicial { get; set; }

        [Required]
        public TimeSpan HoraFinal { get; set; }
    }
}