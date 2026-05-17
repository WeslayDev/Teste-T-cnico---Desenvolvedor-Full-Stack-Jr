using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReservaDeSalaAPI.Data;
using ReservaDeSalaAPI.Models;

namespace ReservaDeSalaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservaController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReservaController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Reserva>>> GetReservas()
        {
            return await _context.Reservas.Include(r => r.Sala).ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Reserva>> GetReserva(int id)
        {
            var reserva = await _context.Reservas.Include(r => r.Sala).FirstOrDefaultAsync(r => r.Id == id);
            if (reserva == null) return NotFound();
            return reserva;
        }

        [HttpPost]
        public async Task<ActionResult> PostReserva(Reserva reserva)
        {
            if (reserva.HoraFinal <= reserva.HoraInicial)
                return BadRequest("A hora final deve ser maior que a hora inicial.");

            bool conflito = await _context.Reservas
                .AnyAsync(r =>
                    r.SalaId == reserva.SalaId &&
                    r.Data.Date == reserva.Data.Date &&
                    (
                        (reserva.HoraInicial < r.HoraFinal && reserva.HoraFinal > r.HoraInicial)
                        ||
                        (r.HoraInicial < reserva.HoraFinal && r.HoraFinal > reserva.HoraInicial)
                    )
                );

            if (conflito)
                return Conflict("Já existe uma reserva neste horário para essa sala.");

            _context.Reservas.Add(reserva);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetReserva), new { id = reserva.Id }, reserva);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutReserva(int id, Reserva reserva)
        {
            if (id != reserva.Id) return BadRequest();

            if (reserva.HoraFinal <= reserva.HoraInicial)
                return BadRequest("A hora final deve ser maior que a hora inicial.");

            bool conflito = await _context.Reservas
                .AnyAsync(r =>
                    r.Id != reserva.Id && r.SalaId == reserva.SalaId &&
                    r.Data.Date == reserva.Data.Date &&
                    (
                        (reserva.HoraInicial < r.HoraFinal && reserva.HoraFinal > r.HoraInicial)
                        ||
                        (r.HoraInicial < reserva.HoraFinal && r.HoraFinal > reserva.HoraInicial)
                    )
                );
            if (conflito)
                return Conflict("Já existe uma reserva neste horário para essa sala.");

            _context.Entry(reserva).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReserva(int id)
        {
            var reserva = await _context.Reservas.FindAsync(id);
            if (reserva == null) return NotFound();

            _context.Reservas.Remove(reserva);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}