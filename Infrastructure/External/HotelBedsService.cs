using Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Infrastructure.External
{
    public class HotelBedsService : IHotelService
    {
        private readonly HttpClient _httpClient;

        public HotelBedsService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> SearchAsync(string city, DateTime checkIn, DateTime checkOut, int guests)
        {
            var requestBody = new
            {
                destination = city,
                checkIn = checkIn.ToString("yyyy-MM-dd"),
                checkOut = checkOut.ToString("yyyy-MM-dd"),
                occupancy = new[]
                {
                new { rooms = 1, adults = guests }
            }
            };

            var content = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.PostAsync("hotel-api-search-endpoint", content);

            return await response.Content.ReadAsStringAsync();
        }
    }
}
