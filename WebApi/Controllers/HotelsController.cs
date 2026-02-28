using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/hotels")]
    public class HotelsController : ControllerBase
    {
        private readonly IHotelService _service;

        public HotelsController(IHotelService service)
        {
            _service = service;
        }

        [Authorize]
        [HttpGet("search")]
        public async Task<IActionResult> Search(string city, DateTime checkIn, DateTime checkOut, int guests)
        {
            var result = await _service.SearchAsync(city, checkIn, checkOut, guests);

            return StatusCode(result.StatusCode, result);
        }

        [Authorize]
        [HttpPost("book")]
        public async Task<IActionResult> Book(HotelBookingRequest request)
        {
            var agentId = int.Parse(
                User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

            var result = await _service.BookAsync(agentId, request);

            return StatusCode(result.StatusCode, result);
        }
    }
}
