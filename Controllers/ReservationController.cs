using Microsoft.AspNetCore.Mvc;
using WebApplication2.Models;
using WebApplication2.Services;

namespace WebApplication2.Controllers
{
    [Route("api/reservation")]
    [ApiController]
    public class ReservationController : ControllerBase
    {
        private readonly MongoDbService _mongoDbService;

        public ReservationController(MongoDbService mongoDbService)
        {
            _mongoDbService = mongoDbService;
        }

        // Book a reservation (POST /api/reservation/book)
        [HttpPost("book")]
        public async Task<IActionResult> BookReservation([FromBody] Reservation reservation)
        {
            if (reservation == null)
            {
                // Log the error
                Console.WriteLine("Received invalid reservation data.");
                return BadRequest(new { message = "Invalid reservation data." });
            }

            // Log the reservation data
            Console.WriteLine($"Reservation received: {reservation.Name}, {reservation.Email}, {reservation.Phone}, {reservation.Date}, {reservation.Time}, {reservation.People}, {reservation.Message}");

            try
            {
                await _mongoDbService.CreateReservationAsync(reservation);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error occurred while saving the reservation: {ex.Message}");
                return StatusCode(500, new { message = "Error saving reservation" });
            }

            return Ok(new { message = "Reservation created successfully!" });
        }

    }
}
